using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class Database : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminTbl",
                columns: table => new
                {
                    AdminID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminMobile = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminTbl", x => x.AdminID);
                });

            migrationBuilder.CreateTable(
                name: "CountryTbl",
                columns: table => new
                {
                    CountryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryTbl", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "PaymentModeTbl",
                columns: table => new
                {
                    PaymentModeID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentModeName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentModeTbl", x => x.PaymentModeID);
                });

            migrationBuilder.CreateTable(
                name: "StateTbl",
                columns: table => new
                {
                    StateID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StateTbl", x => x.StateID);
                    table.ForeignKey(
                        name: "FK_StateTbl_CountryTbl_CountryID",
                        column: x => x.CountryID,
                        principalTable: "CountryTbl",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CityTbl",
                columns: table => new
                {
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CityTbl", x => x.CityID);
                    table.ForeignKey(
                        name: "FK_CityTbl_StateTbl_StateID",
                        column: x => x.StateID,
                        principalTable: "StateTbl",
                        principalColumn: "StateID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosticCompanyTbl",
                columns: table => new
                {
                    DiagnosticComapanyID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiagnosticComapanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyEmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisteredAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosticCompanyTbl", x => x.DiagnosticComapanyID);
                    table.ForeignKey(
                        name: "FK_DiagnosticCompanyTbl_CityTbl_CityID",
                        column: x => x.CityID,
                        principalTable: "CityTbl",
                        principalColumn: "CityID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosticCenterTbl",
                columns: table => new
                {
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CenterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConatactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnosticCompanyID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosticCenterTbl", x => x.DiagnoCenterID);
                    table.ForeignKey(
                        name: "FK_DiagnosticCenterTbl_DiagnosticCompanyTbl_DiagnosticCompanyID",
                        column: x => x.DiagnosticCompanyID,
                        principalTable: "DiagnosticCompanyTbl",
                        principalColumn: "DiagnosticComapanyID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CollectionCenterTbl",
                columns: table => new
                {
                    CollectionCenterID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CollectionCenterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionCenterTbl", x => x.CollectionCenterID);
                    table.ForeignKey(
                        name: "FK_CollectionCenterTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentTbl",
                columns: table => new
                {
                    DepartmentID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentTbl", x => x.DepartmentID);
                    table.ForeignKey(
                        name: "FK_DepartmentTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DoctorTbl",
                columns: table => new
                {
                    DoctorID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsWhatsApp = table.Column<bool>(type: "bit", nullable: false),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorTbl", x => x.DoctorID);
                    table.ForeignKey(
                        name: "FK_DoctorTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeTbl",
                columns: table => new
                {
                    EmployeeID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeTbl", x => x.EmployeeID);
                    table.ForeignKey(
                        name: "FK_EmployeeTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PatientTbl",
                columns: table => new
                {
                    PatientID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiagnosticCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientTbl", x => x.PatientID);
                    table.ForeignKey(
                        name: "FK_PatientTbl_DiagnosticCenterTbl_DiagnosticCenterID",
                        column: x => x.DiagnosticCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StaffTbl",
                columns: table => new
                {
                    StaffID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffTbl", x => x.StaffID);
                    table.ForeignKey(
                        name: "FK_StaffTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestGroupTbl",
                columns: table => new
                {
                    TestGroupID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestGroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestGroupTbl", x => x.TestGroupID);
                    table.ForeignKey(
                        name: "FK_TestGroupTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestMethodTbl",
                columns: table => new
                {
                    TestMethodID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestMethodName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestMethodDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false),
                    DiagonsticCenterDiagnoCenterID = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestMethodTbl", x => x.TestMethodID);
                    table.ForeignKey(
                        name: "FK_TestMethodTbl_DiagnosticCenterTbl_DiagonsticCenterDiagnoCenterID",
                        column: x => x.DiagonsticCenterDiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestUnitTbl",
                columns: table => new
                {
                    UnitID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestUnitTbl", x => x.UnitID);
                    table.ForeignKey(
                        name: "FK_TestUnitTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestRequestTbl",
                columns: table => new
                {
                    TestRequestID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestRequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    TestRequestStatus = table.Column<int>(type: "int", nullable: false),
                    ReportslnDays = table.Column<int>(type: "int", nullable: false),
                    PatientID = table.Column<long>(type: "bigint", nullable: false),
                    ReferalDoctorID = table.Column<long>(type: "bigint", nullable: false),
                    StaffID = table.Column<long>(type: "bigint", nullable: false),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequestTbl", x => x.TestRequestID);
                    table.ForeignKey(
                        name: "FK_TestRequestTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestTbl_DoctorTbl_ReferalDoctorID",
                        column: x => x.ReferalDoctorID,
                        principalTable: "DoctorTbl",
                        principalColumn: "DoctorID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestTbl_PatientTbl_PatientID",
                        column: x => x.PatientID,
                        principalTable: "PatientTbl",
                        principalColumn: "PatientID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestTbl_StaffTbl_StaffID",
                        column: x => x.StaffID,
                        principalTable: "StaffTbl",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestTbl",
                columns: table => new
                {
                    TestID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestReportNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Charges = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DaignosticCenterID = table.Column<long>(type: "bigint", nullable: false),
                    TestGroupID = table.Column<long>(type: "bigint", nullable: false),
                    UnitID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestTbl", x => x.TestID);
                    table.ForeignKey(
                        name: "FK_TestTbl_DiagnosticCenterTbl_DaignosticCenterID",
                        column: x => x.DaignosticCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestTbl_TestGroupTbl_TestGroupID",
                        column: x => x.TestGroupID,
                        principalTable: "TestGroupTbl",
                        principalColumn: "TestGroupID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestTbl_TestUnitTbl_UnitID",
                        column: x => x.UnitID,
                        principalTable: "TestUnitTbl",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestReportTbl",
                columns: table => new
                {
                    TestReportID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReportRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestRequestID = table.Column<long>(type: "bigint", nullable: false),
                    GeneratedByStaffID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestReportTbl", x => x.TestReportID);
                    table.ForeignKey(
                        name: "FK_TestReportTbl_StaffTbl_GeneratedByStaffID",
                        column: x => x.GeneratedByStaffID,
                        principalTable: "StaffTbl",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestReportTbl_TestRequestTbl_TestRequestID",
                        column: x => x.TestRequestID,
                        principalTable: "TestRequestTbl",
                        principalColumn: "TestRequestID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestRequestDiscountTbl",
                columns: table => new
                {
                    TestRequestDiscountID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PercentageAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsPercentile = table.Column<bool>(type: "bit", nullable: false),
                    DiscountAmt = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TestRequestID = table.Column<long>(type: "bigint", nullable: false),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequestDiscountTbl", x => x.TestRequestDiscountID);
                    table.ForeignKey(
                        name: "FK_TestRequestDiscountTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestDiscountTbl_TestRequestTbl_TestRequestID",
                        column: x => x.TestRequestID,
                        principalTable: "TestRequestTbl",
                        principalColumn: "TestRequestID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestRequestPaymentTbl",
                columns: table => new
                {
                    TestRequestPaymentID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CollectedByStaffID = table.Column<long>(type: "bigint", nullable: false),
                    PaymentModeID = table.Column<long>(type: "bigint", nullable: false),
                    TestRequestID = table.Column<long>(type: "bigint", nullable: false),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequestPaymentTbl", x => x.TestRequestPaymentID);
                    table.ForeignKey(
                        name: "FK_TestRequestPaymentTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestPaymentTbl_PaymentModeTbl_PaymentModeID",
                        column: x => x.PaymentModeID,
                        principalTable: "PaymentModeTbl",
                        principalColumn: "PaymentModeID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestPaymentTbl_StaffTbl_CollectedByStaffID",
                        column: x => x.CollectedByStaffID,
                        principalTable: "StaffTbl",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestPaymentTbl_TestRequestTbl_TestRequestID",
                        column: x => x.TestRequestID,
                        principalTable: "TestRequestTbl",
                        principalColumn: "TestRequestID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestRequestTestsTbl",
                columns: table => new
                {
                    TestRequestTestsID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Charges = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TestID = table.Column<long>(type: "bigint", nullable: false),
                    TestRequestID = table.Column<long>(type: "bigint", nullable: false),
                    DiagnoCenterID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestRequestTestsTbl", x => x.TestRequestTestsID);
                    table.ForeignKey(
                        name: "FK_TestRequestTestsTbl_DiagnosticCenterTbl_DiagnoCenterID",
                        column: x => x.DiagnoCenterID,
                        principalTable: "DiagnosticCenterTbl",
                        principalColumn: "DiagnoCenterID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestTestsTbl_TestRequestTbl_TestRequestID",
                        column: x => x.TestRequestID,
                        principalTable: "TestRequestTbl",
                        principalColumn: "TestRequestID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestRequestTestsTbl_TestTbl_TestID",
                        column: x => x.TestID,
                        principalTable: "TestTbl",
                        principalColumn: "TestID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestStandardValueTbl",
                columns: table => new
                {
                    TestStandardValueID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ValueType = table.Column<int>(type: "int", nullable: false),
                    FirstValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TestID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestStandardValueTbl", x => x.TestStandardValueID);
                    table.ForeignKey(
                        name: "FK_TestStandardValueTbl_TestTbl_TestID",
                        column: x => x.TestID,
                        principalTable: "TestTbl",
                        principalColumn: "TestID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestReportDetTbl",
                columns: table => new
                {
                    TestReportDetID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StandardValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestReportID = table.Column<long>(type: "bigint", nullable: false),
                    TestID = table.Column<long>(type: "bigint", nullable: false),
                    TestUnitID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestReportDetTbl", x => x.TestReportDetID);
                    table.ForeignKey(
                        name: "FK_TestReportDetTbl_TestReportTbl_TestReportID",
                        column: x => x.TestReportID,
                        principalTable: "TestReportTbl",
                        principalColumn: "TestReportID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestReportDetTbl_TestTbl_TestID",
                        column: x => x.TestID,
                        principalTable: "TestTbl",
                        principalColumn: "TestID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestReportDetTbl_TestUnitTbl_TestUnitID",
                        column: x => x.TestUnitID,
                        principalTable: "TestUnitTbl",
                        principalColumn: "UnitID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AdminTbl",
                columns: new[] { "AdminID", "AdminAddress", "AdminEmail", "AdminMobile", "FirstName", "LastName", "Password" },
                values: new object[] { 1L, "Karad", "vaibhav@gmail.com", "8482993485", "Vaibhav", "Sathe", "1234" });

            migrationBuilder.InsertData(
                table: "CountryTbl",
                columns: new[] { "CountryID", "CountryName" },
                values: new object[] { 1L, "India" });

            migrationBuilder.InsertData(
                table: "StateTbl",
                columns: new[] { "StateID", "CountryID", "StateName" },
                values: new object[] { 1L, 1L, "Gujrat" });

            migrationBuilder.InsertData(
                table: "CityTbl",
                columns: new[] { "CityID", "CityName", "StateID" },
                values: new object[] { 1L, "Pune", 1L });

            migrationBuilder.InsertData(
                table: "DiagnosticCompanyTbl",
                columns: new[] { "DiagnosticComapanyID", "CityID", "CompanyEmailID", "DiagnosticComapanyName", "LogoFilePath", "RegisteredAddress" },
                values: new object[] { 1L, 1L, "dignotech@gmail.com", "DiagnoTech-Solution", "SVG", "Pune" });

            migrationBuilder.InsertData(
                table: "DiagnosticCenterTbl",
                columns: new[] { "DiagnoCenterID", "Address", "CenterName", "ConatactPerson", "ContactNo", "DiagnosticCompanyID", "EmailID", "MobileNo" },
                values: new object[] { 1L, "Pune", "JayGanesh", "Adity", "7895641589", 1L, "jayganesh@gmail.com", "9561600427" });

            migrationBuilder.InsertData(
                table: "EmployeeTbl",
                columns: new[] { "EmployeeID", "Address", "DiagnoCenterID", "EmailID", "FirstName", "LastName", "MobileNo", "Password" },
                values: new object[] { 1L, "Pune", 1L, "vishal@gmail.com", "Vishal", "Kadam", "7848596231", "1234" });

            migrationBuilder.InsertData(
                table: "StaffTbl",
                columns: new[] { "StaffID", "Address", "DiagnoCenterID", "EmailID", "FirstName", "LastName", "MobileNo", "Password", "Role" },
                values: new object[] { 1L, "Pune", 1L, "kiran@gmail.com", "Kiran", "Patil", "9561234234", "1234", 1 });

            migrationBuilder.CreateIndex(
                name: "IX_CityTbl_StateID",
                table: "CityTbl",
                column: "StateID");

            migrationBuilder.CreateIndex(
                name: "IX_CollectionCenterTbl_DiagnoCenterID",
                table: "CollectionCenterTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentTbl_DiagnoCenterID",
                table: "DepartmentTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticCenterTbl_DiagnosticCompanyID",
                table: "DiagnosticCenterTbl",
                column: "DiagnosticCompanyID");

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticCompanyTbl_CityID",
                table: "DiagnosticCompanyTbl",
                column: "CityID");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorTbl_DiagnoCenterID",
                table: "DoctorTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeTbl_DiagnoCenterID",
                table: "EmployeeTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientTbl_DiagnosticCenterID",
                table: "PatientTbl",
                column: "DiagnosticCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_StaffTbl_DiagnoCenterID",
                table: "StaffTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_StateTbl_CountryID",
                table: "StateTbl",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_TestGroupTbl_DiagnoCenterID",
                table: "TestGroupTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestMethodTbl_DiagonsticCenterDiagnoCenterID",
                table: "TestMethodTbl",
                column: "DiagonsticCenterDiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportDetTbl_TestID",
                table: "TestReportDetTbl",
                column: "TestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportDetTbl_TestReportID",
                table: "TestReportDetTbl",
                column: "TestReportID");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportDetTbl_TestUnitID",
                table: "TestReportDetTbl",
                column: "TestUnitID");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportTbl_GeneratedByStaffID",
                table: "TestReportTbl",
                column: "GeneratedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_TestReportTbl_TestRequestID",
                table: "TestReportTbl",
                column: "TestRequestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestDiscountTbl_DiagnoCenterID",
                table: "TestRequestDiscountTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestDiscountTbl_TestRequestID",
                table: "TestRequestDiscountTbl",
                column: "TestRequestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestPaymentTbl_CollectedByStaffID",
                table: "TestRequestPaymentTbl",
                column: "CollectedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestPaymentTbl_DiagnoCenterID",
                table: "TestRequestPaymentTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestPaymentTbl_PaymentModeID",
                table: "TestRequestPaymentTbl",
                column: "PaymentModeID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestPaymentTbl_TestRequestID",
                table: "TestRequestPaymentTbl",
                column: "TestRequestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTbl_DiagnoCenterID",
                table: "TestRequestTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTbl_PatientID",
                table: "TestRequestTbl",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTbl_ReferalDoctorID",
                table: "TestRequestTbl",
                column: "ReferalDoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTbl_StaffID",
                table: "TestRequestTbl",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTestsTbl_DiagnoCenterID",
                table: "TestRequestTestsTbl",
                column: "DiagnoCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTestsTbl_TestID",
                table: "TestRequestTestsTbl",
                column: "TestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestRequestTestsTbl_TestRequestID",
                table: "TestRequestTestsTbl",
                column: "TestRequestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestStandardValueTbl_TestID",
                table: "TestStandardValueTbl",
                column: "TestID");

            migrationBuilder.CreateIndex(
                name: "IX_TestTbl_DaignosticCenterID",
                table: "TestTbl",
                column: "DaignosticCenterID");

            migrationBuilder.CreateIndex(
                name: "IX_TestTbl_TestGroupID",
                table: "TestTbl",
                column: "TestGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_TestTbl_UnitID",
                table: "TestTbl",
                column: "UnitID");

            migrationBuilder.CreateIndex(
                name: "IX_TestUnitTbl_DiagnoCenterID",
                table: "TestUnitTbl",
                column: "DiagnoCenterID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminTbl");

            migrationBuilder.DropTable(
                name: "CollectionCenterTbl");

            migrationBuilder.DropTable(
                name: "DepartmentTbl");

            migrationBuilder.DropTable(
                name: "EmployeeTbl");

            migrationBuilder.DropTable(
                name: "TestMethodTbl");

            migrationBuilder.DropTable(
                name: "TestReportDetTbl");

            migrationBuilder.DropTable(
                name: "TestRequestDiscountTbl");

            migrationBuilder.DropTable(
                name: "TestRequestPaymentTbl");

            migrationBuilder.DropTable(
                name: "TestRequestTestsTbl");

            migrationBuilder.DropTable(
                name: "TestStandardValueTbl");

            migrationBuilder.DropTable(
                name: "TestReportTbl");

            migrationBuilder.DropTable(
                name: "PaymentModeTbl");

            migrationBuilder.DropTable(
                name: "TestTbl");

            migrationBuilder.DropTable(
                name: "TestRequestTbl");

            migrationBuilder.DropTable(
                name: "TestGroupTbl");

            migrationBuilder.DropTable(
                name: "TestUnitTbl");

            migrationBuilder.DropTable(
                name: "DoctorTbl");

            migrationBuilder.DropTable(
                name: "PatientTbl");

            migrationBuilder.DropTable(
                name: "StaffTbl");

            migrationBuilder.DropTable(
                name: "DiagnosticCenterTbl");

            migrationBuilder.DropTable(
                name: "DiagnosticCompanyTbl");

            migrationBuilder.DropTable(
                name: "CityTbl");

            migrationBuilder.DropTable(
                name: "StateTbl");

            migrationBuilder.DropTable(
                name: "CountryTbl");
        }
    }
}
