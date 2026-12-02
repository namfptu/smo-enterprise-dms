using AutoMapper;
using Common;
using DMS.BUSINESS.Common;
using DMS.BUSINESS.Dtos.MD;
using DMS.CORE;
using DMS.CORE.Entities.MD;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DMS.BUSINESS.Services.MD
{
    public interface IStoreService : IGenericService<TblMdStore, StoreDto>
    {
        Task<IList<StoreDto>> GetAll(BaseMdFilter filter);
        Task<List<StoreDto>> ImportExcel(IFormFile file);
    }
    public class StoreService(AppDbContext dbContext, IMapper mapper) : GenericService<TblMdStore, StoreDto>(dbContext, mapper), IStoreService
    {
        public async Task<IList<StoreDto>> GetAll(BaseMdFilter filter)
        {
            try
            {
                var query = _dbContext.TblMdStore.AsQueryable();
                if (filter.IsActive.HasValue)
                {
                    query = query.Where(x => x.IsActive == filter.IsActive);
                }
                query = query.OrderByDescending(x => x.CreateDate);
                return await base.GetAllMd(query, filter);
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
                var query = _dbContext.TblMdStore.AsQueryable();
                if (!string.IsNullOrWhiteSpace(filter.KeyWord))
                {
                    query = query.Where(x => x.Id.ToString().Contains(filter.KeyWord) || x.OrgCode.Contains(filter.KeyWord));
                }
                if (filter.IsActive.HasValue)
                {
                    query = query.Where(x => x.IsActive == filter.IsActive);
                }
                return await Paging(query, filter);

            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }
        public async Task<List<StoreDto>> ImportExcel(IFormFile file)
        {

            if (file == null || file.Length == 0)
            {
                // Nếu file rỗng thì ném exception hoặc trả null
                throw new ArgumentException("File rỗng");
            }


            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var memStream = new MemoryStream();
            await file.CopyToAsync(memStream);
            memStream.Position = 0;


            using var package = new ExcelPackage(memStream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();
            if (worksheet == null)
            {
                throw new Exception("Không tìm thấy sheet trong file Excel");
            }

            // 5. Xác định số dòng dữ liệu
            var rowCount = worksheet.Dimension.End.Row;

            // 6. Danh sách để chứa các bản ghi mới
            var newProducts = new List<TblMdStore>();

            // 7. Vòng lặp đọc từng dòng trong file Excel (bỏ dòng tiêu đề)
            for (int row = 2; row <= rowCount; row++) // giả sử dòng 1 là tiêu đề
            {
                // Đọc từng cột trong file Excel theo thứ tự
                var code = worksheet.Cells[row, 1].Text?.Trim(); // Cột A: Mã hàng hóa
                var text = worksheet.Cells[row, 2].Text?.Trim(); // Cột B: Tên hàng hóa
                var orgCode = worksheet.Cells[row, 3].Text?.Trim();
                var dischardPoint = worksheet.Cells[row, 4].Text?.Trim();
                var email = worksheet.Cells[row, 5].Text?.Trim();
                var phone = worksheet.Cells[row, 6].Text?.Trim();
                var description = worksheet.Cells[row, 7].Text?.Trim();

                // Nếu tất cả đều rỗng => bỏ qua dòng đó
                if (string.IsNullOrEmpty(code))
                {
                    continue;
                }
                // Kiểm tra xem sản phẩm đã tồn tại chưa (theo Code)
                var existingStore = await _dbContext.TblMdStore
                    .FirstOrDefaultAsync(x => x.Code == code);

                if (existingStore == null)
                {

                    var entity = new TblMdStore
                    {
                        Id = Guid.NewGuid().ToString(),
                        Code = code,
                        Text = text,
                        OrgCode = orgCode, 
                        DischardPoint = dischardPoint, 
                        Email = email,
                        Phone = phone,
                         Description = description,


                        IsActive = true, // mặc định active
                    };
                    newProducts.Add(entity);
                }
                else
                {

                    throw new Exception($"Đã có đơn vị tồn tại trong hệ thống");
                }
            }

            // Thêm danh sách bản ghi mới vào DB
            if (newProducts.Any())
            {
                _dbContext.TblMdStore.AddRange(newProducts);
                await _dbContext.SaveChangesAsync();
            }
            var dtos = _mapper.Map<List<StoreDto>>(newProducts);

            return dtos;
        }
        public override async Task<StoreDto> Add(IDto data)
        {
            try
            {
                var Dto = data as StoreDto;
                var errors = new List<string>();

                if (Dto == null)
                    throw new Exception("Dữ liệu không hợp lệ");
                Dto.Id = Guid.NewGuid().ToString();

              

                bool exists = await _dbContext.TblMdStore
       .AnyAsync(x => x.Code == Dto.Code
                      && x.OrgCode == Dto.OrgCode
                      && x.Id != Dto.Id);

                if (exists)
                {
                    throw new ValidationException($"CustomerCode '{Dto.Code}' đã tồn tại với OrgCode '{Dto.OrgCode}'");
                }
                if (errors.Any())
                    throw new ArgumentException($"Dữ liệu không hợp lệ: {string.Join(", ", errors)}");




                // ✅ Gọi base để lưu
                return await base.Add(Dto);
            }
            catch (Exception ex)
            {
                Status = false;
                Exception = ex;
                return null;
            }
        }

        public override async Task<StoreDto> Update(IDto data)
        {
            try
            {
                var errors = new List<string>();

                if (data is not StoreDto Dto)
                    throw new ArgumentException("Dữ liệu không hợp lệ");

                // ✅ Validate Id
                if (string.IsNullOrWhiteSpace(Dto.Id))
                    throw new ArgumentException("Không tìm được Id");

                // ✅ Tìm entity theo Id
                var entity = await _dbContext.TblMdStore
                    .FirstOrDefaultAsync(x => x.Id == Dto.Id);

                if (entity == null)
                    throw new InvalidOperationException("Bản ghi không tồn tại");

              

                bool exists = await _dbContext.TblMdStore
     .AnyAsync(x => x.Code == Dto.Code
                    && x.OrgCode == Dto.OrgCode
                    && x.Id != Dto.Id);

                if (exists)
                {
                    throw new ValidationException($"CustomerCode '{Dto.Code}' đã tồn tại với OrgCode '{Dto.OrgCode}'");
                }

                if (exists)
                    throw new InvalidOperationException("Mã code đã tồn tại");
                if (errors.Any())
                    throw new ArgumentException($"Dữ liệu không hợp lệ: {string.Join(", ", errors)}");



                _dbContext.TblMdStore.Update(entity);
                await _dbContext.SaveChangesAsync();

                return _mapper.Map<StoreDto>(entity);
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
