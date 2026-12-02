using AutoMapper;
using Common;
using DMS.BUSINESS.Common;
using DMS.BUSINESS.Dtos.PO;
using DMS.CORE;
using DMS.CORE.Entities.MD;
using DMS.CORE.Entities.PO;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DMS.BUSINESS.Services.PO
{
    public interface IPoService : IGenericService<TblPoHhk, PoHhkDto>
    {
        Task<PoHhkDto> CreateOrder(PoHhkCreateDto createDto);
        Task<PoHhkDto> GetOrderByCode(string code);
        Task<IList<PoHhkDto>> GetAllOrders(BaseFilter filter);
        Task<IList<PoHhkDetailDto>> GetOrderDetails(string headerCode);
        Task<IList<PoHhkHistoryDto>> GetOrderHistory(string headerCode);
    }

    public class PoService : GenericService<TblPoHhk, PoHhkDto>, IPoService
    {
        public PoService(AppDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
        {
        }

        /// <summary>
        /// Create a new order with details and initial history record
        /// </summary>
        public async Task<PoHhkDto> CreateOrder(PoHhkCreateDto createDto)
        {
            try
            {
                using var transaction = await _dbContext.Database.BeginTransactionAsync();

                try
                {
                    static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

                    // Generate unique order code
                    var orderCode = await GenerateOrderCode();
                    var now = DateTime.Now;

                    // 1. Create header record (T_PO_HHK)
                    // Ensure DeliveryDate is never null (DB column is NOT NULL)
                    var effectiveDeliveryDate = createDto.DeliveryDate
                        ?? createDto.ReceiptDate
                        ?? createDto.OrderDate
                        ?? now;

                    // Resolve transport type: prefer payload; if missing, infer from vehicle
                    var transportTypeCode = Clean(createDto.TransportType);
                    TblMdTransportType? transportType = null;
                    if (string.IsNullOrEmpty(transportTypeCode) && !string.IsNullOrEmpty(createDto.VehicleCode))
                    {
                        var vehicle = await _dbContext.TblMdTransportVehicle
                            .AsNoTracking()
                            .FirstOrDefaultAsync(v => v.Code == createDto.VehicleCode);
                        transportTypeCode = Clean(vehicle?.Type);
                        if (!string.IsNullOrEmpty(transportTypeCode))
                        {
                            transportType = await _dbContext.TblMdTransportType
                                .AsNoTracking()
                                .FirstOrDefaultAsync(t => t.Code == transportTypeCode);
                        }
                    }
                    else if (!string.IsNullOrEmpty(transportTypeCode))
                    {
                        transportType = await _dbContext.TblMdTransportType
                            .AsNoTracking()
                            .FirstOrDefaultAsync(t => t.Code == transportTypeCode);
                    }

                    var header = new TblPoHhk
                    {
                        Code = orderCode,
                        CustomerCode = Clean(createDto.CustomerCode),
                        CustomerName = Clean(createDto.CustomerName),
                        OrderDate = createDto.OrderDate ?? now,
                        DeliveryDate = effectiveDeliveryDate,
                        ReceiptDate = createDto.ReceiptDate,
                        TransportType = transportTypeCode,
                        VehicleCode = Clean(createDto.VehicleCode),
                        VehicleInfo = Clean(createDto.VehicleInfo),
                        // Store transport type NAME into VehicleUnit (and keep CODE in TransportType)
                        VehicleUnit = string.IsNullOrEmpty(Clean(createDto.VehicleUnit))
                            ? (transportType?.Name ?? string.Empty)
                            : Clean(createDto.VehicleUnit)!,
                        StorageCode = Clean(createDto.StorageCode),
                        StorageName = Clean(createDto.StorageName),
                        Representative = Clean(createDto.Representative),
                        Email = Clean(createDto.Email),
                        Phone = Clean(createDto.Phone),
                        Note = Clean(createDto.Note),
                        Status = "1", // Khởi tạo

                        // Audit fields
                    
                    };

                    _dbContext.TblPoHhk.Add(header);
                    await _dbContext.SaveChangesAsync();

                    // 2. Create detail records (T_PO_HHK_DETAIL)
                    if (createDto.Items != null && createDto.Items.Any())
                    {
                        var indexedItems = createDto.Items.Select((it, i) => new { it, idx = i + 1 });
                        foreach (var entry in indexedItems)
                        {
                            var item = entry.it;
                            var matCode = Clean(item.MaterialCode)!;
                            var unitCode = Clean(item.UnitCode)!;
                            var numberItem = item.NumberItem ?? entry.idx;

                            // If a detail with the same (HeaderCode, MaterialCode) already exists, update its quantity
                            var existingDetail = await _dbContext.TblPoHhkDetail
                                .AsTracking()
                                .FirstOrDefaultAsync(d => d.HeaderCode == orderCode && d.MaterialCode == matCode);

                            if (existingDetail != null)
                            {
                                // Set exact quantity from frontend for this item
                                existingDetail.Quantity = item.Quantity;
                                existingDetail.UnitCode = unitCode;
                                existingDetail.NumberItem = numberItem;
                            }
                            else
                            {
                                var detail = new TblPoHhkDetail
                                {
                                    HeaderCode = orderCode,
                                    MaterialCode = matCode,
                                    NumberItem = numberItem,
                                    Quantity = item.Quantity,
                                    ApproveQuantity = 0, // Default 0
                                    RealQuantity = 0,    // Default 0
                                    UnitCode = unitCode,
                                };

                                _dbContext.TblPoHhkDetail.Add(detail);
                            }
                        }

                        await _dbContext.SaveChangesAsync();
                    }

                    // 3. Create initial history record (T_PO_HHK_HISTORY)
                    var history = new TblPoHhkHistory
                    {
                        Pkid = Guid.NewGuid().ToString(),
                        HeaderCode = orderCode,
                        Status = "1", // Khởi tạo
                        Notes = "Đơn hàng được tạo mới",
                        StatusDate = now,

                      
                    };

                    _dbContext.TblPoHhkHistory.Add(history);
                    await _dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();

                    // Return created order
                    return _mapper.Map<PoHhkDto>(header);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception($"Lỗi khi tạo đơn hàng: {ex.Message}", ex);
                }
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }

        /// <summary>
        /// Generate unique order code (format: PO + YYYYMMDD + sequence)
        /// </summary>
        private async Task<string> GenerateOrderCode()
        {
            var datePrefix = DateTime.Now.ToString("yyyyMMdd");
            var prefix = $"PO{datePrefix}";

            // Get max sequence for today
            var lastCode = await _dbContext.TblPoHhk
                .Where(x => x.Code.StartsWith(prefix))
                .OrderByDescending(x => x.Code)
                .Select(x => x.Code)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (!string.IsNullOrEmpty(lastCode) && lastCode.Length >= prefix.Length + 4)
            {
                var seqStr = lastCode.Substring(prefix.Length);
                if (int.TryParse(seqStr, out int lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }

            return $"{prefix}{sequence:D4}";
        }

        /// <summary>
        /// Get order by code
        /// </summary>
        public async Task<PoHhkDto> GetOrderByCode(string code)
        {
            try
            {
                var order = await _dbContext.TblPoHhk
                    .FirstOrDefaultAsync(x => x.Code == code);

                return _mapper.Map<PoHhkDto>(order);
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }

        /// <summary>
        /// Get all orders with filter
        /// </summary>
        public async Task<IList<PoHhkDto>> GetAllOrders(BaseFilter filter)
        {
            try
            {
                var query = _dbContext.TblPoHhk.AsQueryable();

                if (!string.IsNullOrWhiteSpace(filter.KeyWord))
                {
                    query = query.Where(x => 
                        x.Code.Contains(filter.KeyWord) || 
                        x.CustomerName.Contains(filter.KeyWord) ||
                        x.CustomerCode.Contains(filter.KeyWord));
                }

                query = query.OrderByDescending(x => x.CreateDate);

                var result = await query.ToListAsync();
                return _mapper.Map<IList<PoHhkDto>>(result);
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }

        /// <summary>
        /// Get order details by header code
        /// </summary>
        public async Task<IList<PoHhkDetailDto>> GetOrderDetails(string headerCode)
        {
            try
            {
                var details = await _dbContext.TblPoHhkDetail
                    .Where(x => x.HeaderCode == headerCode)
                    .OrderBy(x => x.NumberItem)
                    .ToListAsync();

                return _mapper.Map<IList<PoHhkDetailDto>>(details);
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }

        /// <summary>
        /// Get order history by header code
        /// </summary>
        public async Task<IList<PoHhkHistoryDto>> GetOrderHistory(string headerCode)
        {
            try
            {
                var history = await _dbContext.TblPoHhkHistory
                    .Where(x => x.HeaderCode == headerCode)
                    .OrderByDescending(x => x.StatusDate)
                    .ToListAsync();

                return _mapper.Map<IList<PoHhkHistoryDto>>(history);
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }

        public override async Task<PagedResponseDto> Search(BaseFilter filter)
        {
            try
            {
                var query = _dbContext.TblPoHhk.AsQueryable();

                if (!string.IsNullOrWhiteSpace(filter.KeyWord))
                {
                    query = query.Where(x => 
                        x.Code.Contains(filter.KeyWord) || 
                        x.CustomerName.Contains(filter.KeyWord) ||
                        x.CustomerCode.Contains(filter.KeyWord));
                }

                query = query.OrderByDescending(x => x.CreateDate);
                return await Paging(query, filter);
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }
    }
}
