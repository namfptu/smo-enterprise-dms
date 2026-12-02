using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMS.CORE.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "ORDER_SEQUENCE");

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNT",
                columns: table => new
                {
                    USER_NAME = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    FULL_NAME = table.Column<string>(type: "NVARCHAR(255)", nullable: false),
                    USER_ID = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    PASSWORD = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    PHONE_NUMBER = table.Column<string>(type: "VARCHAR(10)", nullable: true),
                    EMAIL = table.Column<string>(type: "VARCHAR(255)", nullable: true),
                    ADDRESS = table.Column<string>(type: "NVARCHAR(255)", nullable: true),
                    ACCOUNT_TYPE = table.Column<string>(type: "VARCHAR(10)", nullable: true),
                    ORG_CODE = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    URL_IMAGE = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    FACE_ID = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNT", x => x.USER_NAME);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNT_CUSTOMER",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CUSTOMER_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    USER_NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNT_CUSTOMER", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNT_ORG",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    USERNAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ORG_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNT_ORG", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNTGROUP",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    NOTES = table.Column<string>(type: "NVARCHAR(255)", nullable: true),
                    ROLE_CODE = table.Column<string>(type: "VARCHAR(255)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNTGROUP", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACTIONLOG",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    USER_NAME = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    ACTION_URL = table.Column<string>(type: "NVARCHAR(255)", nullable: false),
                    REQUEST_DATA = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    REQUEST_TIME = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RESPONSE_DATA = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    RESPONSE_TIME = table.Column<DateTime>(type: "datetime2", nullable: true),
                    STATUS_CODE = table.Column<int>(type: "int", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACTIONLOG", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_APP_VERSION",
                columns: table => new
                {
                    VERSION_CODE = table.Column<int>(type: "int", nullable: false),
                    VERSION_NAME = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IS_REQUIRED_UPDATE = table.Column<bool>(type: "bit", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_APP_VERSION", x => x.VERSION_CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_CONFIG_TEMPLATE",
                columns: table => new
                {
                    CODE = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR(255)", nullable: false),
                    HTML_SOURCE = table.Column<string>(type: "NVARCHAR(2550)", nullable: true),
                    TITLE = table.Column<string>(type: "NVARCHAR(550)", nullable: true),
                    TYPE = table.Column<string>(type: "VARCHAR(255)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_CONFIG_TEMPLATE", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_MENU",
                columns: table => new
                {
                    ID = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR(255)", nullable: false),
                    P_ID = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    ORDER_NUMBER = table.Column<int>(type: "int", nullable: false),
                    URL = table.Column<string>(type: "VARCHAR(255)", nullable: true),
                    ICON = table.Column<string>(type: "VARCHAR(255)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_MENU", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_MESSAGE",
                columns: table => new
                {
                    CODE = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    LANG = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    VALUE = table.Column<string>(type: "NVARCHAR(255)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_MESSAGE", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ORGANIZE",
                columns: table => new
                {
                    Id = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PId = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    ORDER_NUMBER = table.Column<int>(type: "int", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ORGANIZE", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_RIGHT",
                columns: table => new
                {
                    Id = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(50)", nullable: false),
                    PId = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    ORDER_NUMBER = table.Column<int>(type: "int", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_RIGHT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_SYSTEM_TRACE",
                columns: table => new
                {
                    CODE = table.Column<string>(type: "varchar(50)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    TYPE = table.Column<string>(type: "varchar(50)", nullable: false),
                    ADDRESS = table.Column<string>(type: "varchar(255)", nullable: false),
                    INTERVAL = table.Column<int>(type: "int", nullable: false),
                    NOTE = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    STATUS = table.Column<bool>(type: "bit", nullable: true),
                    LOG = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    LAST_CHECK_TIME = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_SYSTEM_TRACE", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_CM_FILE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    REFRENCE_FILE_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_SIZE = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PATH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_NAME_KHONG_DAU = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_ALLOW_DELETE = table.Column<bool>(type: "bit", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_CM_FILE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_ACCOUNT_TYPE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "NVARCHAR(255)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_ACCOUNT_TYPE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_CUSTOMER",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CUSTOMER_CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FULL_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SHORT_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ADDRESS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VAT_NUMBER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMAIL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_SEND_ONLY_REJECT = table.Column<bool>(type: "bit", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_CUSTOMER", x => x.ID);
                    table.UniqueConstraint("AK_T_MD_CUSTOMER_CUSTOMER_CODE", x => x.CUSTOMER_CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_CUSTOMER_ORG",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CUSTOMER_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ORG_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_CUSTOMER_ORG", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_PRODUCT_TYPE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_PRODUCT_TYPE", x => x.ID);
                    table.UniqueConstraint("AK_T_MD_PRODUCT_TYPE_CODE", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_STORAGE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_STORAGE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_STORE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TEXT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ORG_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DISCHARD_POINT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EMAIL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PHONE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_STORE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_TEMPLATE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FILE_PATH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    THUMB_PATH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    THUMB_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TEMP_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_TEMPLATE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_TEMPLATE_TYPE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_TEMPLATE_TYPE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_TRANSPORT_TYPE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_TRANSPORT_TYPE", x => x.ID);
                    table.UniqueConstraint("AK_T_MD_TRANSPORT_TYPE_CODE", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_TRANSPORT_UNIT",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_TRANSPORT_UNIT", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_UNIT_PRODUCT",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_UNIT_PRODUCT", x => x.ID);
                    table.UniqueConstraint("AK_T_MD_UNIT_PRODUCT_CODE", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_PO_HHK",
                columns: table => new
                {
                    CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CUSTOMER_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CUSTOMER_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ORDER_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELIVERY_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RECEIPT_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TRANSPORT_TYPE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VEHICLE_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VEHICLE_INFO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VEHICLE_UNIT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STORAGE_CODE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STORAGE_NAME = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    REPRESENTATIVE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMAIL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PHONE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOTE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STATUS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PO_HHK", x => x.CODE);
                });

            migrationBuilder.CreateTable(
                name: "T_PO_HHK_DETAIL",
                columns: table => new
                {
                    HEADER_CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MATERIAL_CODE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NUMBER_ITEM = table.Column<int>(type: "int", nullable: true),
                    QUANTITY = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APPROVE_QUANTITY = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    REAL_QUANTITY = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UNIT_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PO_HHK_DETAIL", x => new { x.HEADER_CODE, x.MATERIAL_CODE });
                });

            migrationBuilder.CreateTable(
                name: "T_PO_HHK_HISTORY",
                columns: table => new
                {
                    PKID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HEADER_CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STATUS = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NOTES = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    STATUS_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PO_HHK_HISTORY", x => x.PKID);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_REFRESH_TOKEN",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    USER_NAME = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    REFRESH_TOKEN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EXPIRE_TIME = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_REFRESH_TOKEN", x => x.ID);
                    table.ForeignKey(
                        name: "FK_T_AD_REFRESH_TOKEN_T_AD_ACCOUNT_USER_NAME",
                        column: x => x.USER_NAME,
                        principalTable: "T_AD_ACCOUNT",
                        principalColumn: "USER_NAME",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNT_ACCOUNTGROUP",
                columns: table => new
                {
                    USER_NAME = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    GROUP_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNT_ACCOUNTGROUP", x => new { x.USER_NAME, x.GROUP_ID });
                    table.ForeignKey(
                        name: "FK_T_AD_ACCOUNT_ACCOUNTGROUP_T_AD_ACCOUNTGROUP_GROUP_ID",
                        column: x => x.GROUP_ID,
                        principalTable: "T_AD_ACCOUNTGROUP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_AD_ACCOUNT_ACCOUNTGROUP_T_AD_ACCOUNT_USER_NAME",
                        column: x => x.USER_NAME,
                        principalTable: "T_AD_ACCOUNT",
                        principalColumn: "USER_NAME",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNT_RIGHT",
                columns: table => new
                {
                    USER_NAME = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    RIGHT_ID = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IS_ADDED = table.Column<bool>(type: "bit", nullable: true),
                    IS_REMOVED = table.Column<bool>(type: "bit", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNT_RIGHT", x => new { x.USER_NAME, x.RIGHT_ID });
                    table.ForeignKey(
                        name: "FK_T_AD_ACCOUNT_RIGHT_T_AD_ACCOUNT_USER_NAME",
                        column: x => x.USER_NAME,
                        principalTable: "T_AD_ACCOUNT",
                        principalColumn: "USER_NAME",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_AD_ACCOUNT_RIGHT_T_AD_RIGHT_RIGHT_ID",
                        column: x => x.RIGHT_ID,
                        principalTable: "T_AD_RIGHT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_ACCOUNTGROUP_RIGHT",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GROUP_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RIGHT_ID = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_DELETED = table.Column<bool>(type: "bit", nullable: true),
                    DELETE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DELETE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_ACCOUNTGROUP_RIGHT", x => x.ID);
                    table.ForeignKey(
                        name: "FK_T_AD_ACCOUNTGROUP_RIGHT_T_AD_ACCOUNTGROUP_GROUP_ID",
                        column: x => x.GROUP_ID,
                        principalTable: "T_AD_ACCOUNTGROUP",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_AD_ACCOUNTGROUP_RIGHT_T_AD_RIGHT_RIGHT_ID",
                        column: x => x.RIGHT_ID,
                        principalTable: "T_AD_RIGHT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_AD_MENU_RIGHT",
                columns: table => new
                {
                    MenuId = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    RightId = table.Column<string>(type: "VARCHAR(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AD_MENU_RIGHT", x => new { x.MenuId, x.RightId });
                    table.ForeignKey(
                        name: "FK_T_AD_MENU_RIGHT_T_AD_MENU_MenuId",
                        column: x => x.MenuId,
                        principalTable: "T_AD_MENU",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_AD_MENU_RIGHT_T_AD_RIGHT_RightId",
                        column: x => x.RightId,
                        principalTable: "T_AD_RIGHT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_UNLOADPOINT",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CUSTOMER_ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_UNLOADPOINT", x => x.ID);
                    table.ForeignKey(
                        name: "FK_T_MD_UNLOADPOINT_T_MD_CUSTOMER_CUSTOMER_ID",
                        column: x => x.CUSTOMER_ID,
                        principalTable: "T_MD_CUSTOMER",
                        principalColumn: "CUSTOMER_CODE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_TRANSPORT_VEHICLE",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TYPE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CAPACITY = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DRIVER = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_TRANSPORT_VEHICLE", x => x.ID);
                    table.ForeignKey(
                        name: "FK_T_MD_TRANSPORT_VEHICLE_T_MD_TRANSPORT_TYPE_TYPE",
                        column: x => x.TYPE,
                        principalTable: "T_MD_TRANSPORT_TYPE",
                        principalColumn: "CODE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_MD_PRODUCT_LIST",
                columns: table => new
                {
                    ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CODE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TYPE = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UNIT = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: true),
                    CREATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    UPDATE_BY = table.Column<string>(type: "VARCHAR(50)", nullable: true),
                    CREATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_MD_PRODUCT_LIST", x => x.ID);
                    table.ForeignKey(
                        name: "FK_T_MD_PRODUCT_LIST_T_MD_PRODUCT_TYPE_TYPE",
                        column: x => x.TYPE,
                        principalTable: "T_MD_PRODUCT_TYPE",
                        principalColumn: "CODE",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_MD_PRODUCT_LIST_T_MD_UNIT_PRODUCT_UNIT",
                        column: x => x.UNIT,
                        principalTable: "T_MD_UNIT_PRODUCT",
                        principalColumn: "CODE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_AD_ACCOUNT_ACCOUNTGROUP_GROUP_ID",
                table: "T_AD_ACCOUNT_ACCOUNTGROUP",
                column: "GROUP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_T_AD_ACCOUNT_RIGHT_RIGHT_ID",
                table: "T_AD_ACCOUNT_RIGHT",
                column: "RIGHT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_T_AD_ACCOUNTGROUP_RIGHT_GROUP_ID",
                table: "T_AD_ACCOUNTGROUP_RIGHT",
                column: "GROUP_ID");

            migrationBuilder.CreateIndex(
                name: "IX_T_AD_ACCOUNTGROUP_RIGHT_RIGHT_ID",
                table: "T_AD_ACCOUNTGROUP_RIGHT",
                column: "RIGHT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_T_AD_MENU_RIGHT_RightId",
                table: "T_AD_MENU_RIGHT",
                column: "RightId");

            migrationBuilder.CreateIndex(
                name: "IX_T_AD_REFRESH_TOKEN_USER_NAME",
                table: "T_AD_REFRESH_TOKEN",
                column: "USER_NAME");

            migrationBuilder.CreateIndex(
                name: "IX_T_MD_PRODUCT_LIST_TYPE",
                table: "T_MD_PRODUCT_LIST",
                column: "TYPE");

            migrationBuilder.CreateIndex(
                name: "IX_T_MD_PRODUCT_LIST_UNIT",
                table: "T_MD_PRODUCT_LIST",
                column: "UNIT");

            migrationBuilder.CreateIndex(
                name: "IX_T_MD_TRANSPORT_VEHICLE_TYPE",
                table: "T_MD_TRANSPORT_VEHICLE",
                column: "TYPE");

            migrationBuilder.CreateIndex(
                name: "IX_T_MD_UNLOADPOINT_CUSTOMER_ID",
                table: "T_MD_UNLOADPOINT",
                column: "CUSTOMER_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNT_ACCOUNTGROUP");

            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNT_CUSTOMER");

            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNT_ORG");

            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNT_RIGHT");

            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNTGROUP_RIGHT");

            migrationBuilder.DropTable(
                name: "T_AD_ACTIONLOG");

            migrationBuilder.DropTable(
                name: "T_AD_APP_VERSION");

            migrationBuilder.DropTable(
                name: "T_AD_CONFIG_TEMPLATE");

            migrationBuilder.DropTable(
                name: "T_AD_MENU_RIGHT");

            migrationBuilder.DropTable(
                name: "T_AD_MESSAGE");

            migrationBuilder.DropTable(
                name: "T_AD_ORGANIZE");

            migrationBuilder.DropTable(
                name: "T_AD_REFRESH_TOKEN");

            migrationBuilder.DropTable(
                name: "T_AD_SYSTEM_TRACE");

            migrationBuilder.DropTable(
                name: "T_CM_FILE");

            migrationBuilder.DropTable(
                name: "T_MD_ACCOUNT_TYPE");

            migrationBuilder.DropTable(
                name: "T_MD_CUSTOMER_ORG");

            migrationBuilder.DropTable(
                name: "T_MD_PRODUCT_LIST");

            migrationBuilder.DropTable(
                name: "T_MD_STORAGE");

            migrationBuilder.DropTable(
                name: "T_MD_STORE");

            migrationBuilder.DropTable(
                name: "T_MD_TEMPLATE");

            migrationBuilder.DropTable(
                name: "T_MD_TEMPLATE_TYPE");

            migrationBuilder.DropTable(
                name: "T_MD_TRANSPORT_UNIT");

            migrationBuilder.DropTable(
                name: "T_MD_TRANSPORT_VEHICLE");

            migrationBuilder.DropTable(
                name: "T_MD_UNLOADPOINT");

            migrationBuilder.DropTable(
                name: "T_PO_HHK");

            migrationBuilder.DropTable(
                name: "T_PO_HHK_DETAIL");

            migrationBuilder.DropTable(
                name: "T_PO_HHK_HISTORY");

            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNTGROUP");

            migrationBuilder.DropTable(
                name: "T_AD_MENU");

            migrationBuilder.DropTable(
                name: "T_AD_RIGHT");

            migrationBuilder.DropTable(
                name: "T_AD_ACCOUNT");

            migrationBuilder.DropTable(
                name: "T_MD_PRODUCT_TYPE");

            migrationBuilder.DropTable(
                name: "T_MD_UNIT_PRODUCT");

            migrationBuilder.DropTable(
                name: "T_MD_TRANSPORT_TYPE");

            migrationBuilder.DropTable(
                name: "T_MD_CUSTOMER");

            migrationBuilder.DropSequence(
                name: "ORDER_SEQUENCE");
        }
    }
}
