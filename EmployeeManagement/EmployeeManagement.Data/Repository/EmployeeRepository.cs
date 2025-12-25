using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Core.Models;
using EmployeeManagement.Data.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


//using EmployeeManagement.Data.DbContext;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Data.Repository
{
    public class EmployeeRepository : IEmployeeInterface
    {
        private readonly EmployeeDbContext _context;
        private readonly ILogger<EmployeeRepository> _logger;


        public EmployeeRepository(EmployeeDbContext context, ILogger<EmployeeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }


        //public IEnumerable<EmployeeMaster> GetAll()
        //{
        //    return _context.EmployeeMasters
        //        .FromSqlRaw("EXEC usp_Employee_GetAll")
        //        .ToList();
        //}

        //public IEnumerable<EmployeeMaster> GetAll()
        //{
        //    try
        //    {
        //        var employees = _context.EmployeeMasters
        //            .FromSqlRaw("EXEC dbo.usp_Employee_GetAll")
        //            .AsNoTracking()
        //            .ToList();

        //        // Handle null: return empty list if no records
        //        return employees ?? new List<EmployeeMaster>();
        //    }
        //    catch
        //    {
        //        // Log error (optional)
        //        return new List<EmployeeMaster>();
        //    }
        //}

        public IEnumerable<EmployeeMaster> GetAll()
        {
            try
            {
                var employees = _context.EmployeeMasters
                    .FromSqlRaw("EXEC dbo.usp_Employee_GetAll")
                    .AsNoTracking()
                    .ToList();

                foreach (var emp in employees)
                {
                    emp.Country = _context.Countries.AsNoTracking().FirstOrDefault(c => c.Row_Id == emp.CountryId);
                    emp.State = _context.States.AsNoTracking().FirstOrDefault(s => s.Row_Id == emp.StateId);
                    emp.City = _context.Cities.AsNoTracking().FirstOrDefault(ci => ci.Row_Id == emp.CityId);
                }

                return employees;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<EmployeeMaster>();
            }
        }



        //    public int Add(EmployeeMaster employee)
        //    {
        //        var parameters = new[]
        //        {
        //    new SqlParameter("@EmployeeCode", employee.EmployeeCode),
        //    new SqlParameter("@FirstName", employee.FirstName),
        //    new SqlParameter("@LastName", employee.LastName ?? (object)DBNull.Value),
        //    new SqlParameter("@CountryId", employee.CountryId),
        //    new SqlParameter("@StateId", employee.StateId),
        //    new SqlParameter("@CityId", employee.CityId),
        //    new SqlParameter("@EmailAddress", employee.EmailAddress),
        //    new SqlParameter("@MobileNumber", employee.MobileNumber),
        //    new SqlParameter("@PanNumber", employee.PanNumber),
        //    new SqlParameter("@PassportNumber", employee.PassportNumber),
        //    new SqlParameter("@ProfileImage", employee.ProfileImage ?? (object)DBNull.Value),
        //    new SqlParameter("@Gender", (object?)employee.Gender ?? DBNull.Value),
        //    new SqlParameter("@IsActive", employee.IsActive),
        //    new SqlParameter("@DateOfBirth", employee.DateOfBirth),
        //    new SqlParameter("@DateOfJoinee", employee.DateOfJoinee ?? (object)DBNull.Value),
        //    new SqlParameter("@CreatedDate", employee.CreatedDate),
        //    new SqlParameter("@IsDeleted", employee.IsDeleted),
        //    new SqlParameter("@DeletedDate", employee.DeletedDate ?? (object)DBNull.Value)
        //};

        //        return _context.Database.ExecuteSqlRaw(
        //            @"EXEC usp_Employee_Insert 
        //        @EmployeeCode, @FirstName, @LastName, @CountryId, @StateId, @CityId,
        //        @EmailAddress, @MobileNumber, @PanNumber, @PassportNumber, @ProfileImage,
        //        @Gender, @IsActive, @DateOfBirth, @DateOfJoinee, @CreatedDate,
        //        @IsDeleted, @DeletedDate",
        //            parameters
        //        );
        //    }

        private object DbVal(object value)
        {
            if (value == null) return DBNull.Value;
            // treat empty string as null
            if (value is string s && string.IsNullOrWhiteSpace(s)) return DBNull.Value;
            return value;
        }

        // Build safe SqlParameter with explicit DbType where helpful
        private SqlParameter MakeParam(string name, object value, SqlDbType? dbType = null)
        {
            var val = DbVal(value);
            var p = new SqlParameter(name, val);
            if (dbType.HasValue) p.SqlDbType = dbType.Value;
            return p;
        }

        // The Add method returns int (rows affected) or you can change to return new id if SP returns it.
        public int Add(EmployeeMaster employee)
        {
            // Defensive: null-check
            if (employee == null) throw new ArgumentNullException(nameof(employee));

            // Normalize / ensure required date values
            // If DateOfBirth is required (table NOT NULL), enforce it here before DB call
            if (employee.DateOfBirth == default)
                throw new ArgumentException("DateOfBirth is required and cannot be default(DateTime).");

            if (employee.CreatedDate == default)
                employee.CreatedDate = DateTime.Now;

            // Build parameters exactly matching your SP parameter names
            var parameters = new List<SqlParameter>
        {
            MakeParam("@EmployeeCode", employee.EmployeeCode, SqlDbType.NVarChar),
            MakeParam("@FirstName", employee.FirstName, SqlDbType.NVarChar),
            MakeParam("@LastName", employee.LastName, SqlDbType.NVarChar),
            MakeParam("@CountryId", employee.CountryId > 0 ? (object)employee.CountryId : DBNull.Value, SqlDbType.Int),
            MakeParam("@StateId", employee.StateId > 0 ? (object)employee.StateId : DBNull.Value, SqlDbType.Int),
            MakeParam("@CityId", employee.CityId > 0 ? (object)employee.CityId : DBNull.Value, SqlDbType.Int),
            MakeParam("@EmailAddress", employee.EmailAddress, SqlDbType.NVarChar),
            MakeParam("@MobileNumber", employee.MobileNumber, SqlDbType.NVarChar),
            MakeParam("@PanNumber", employee.PanNumber, SqlDbType.NVarChar),
            MakeParam("@PassportNumber", employee.PassportNumber, SqlDbType.NVarChar),
            MakeParam("@ProfileImage", employee.ProfileImage, SqlDbType.NVarChar),
            // Gender is nullable byte? in model; pass DBNull when null
            MakeParam("@Gender", employee.Gender.HasValue ? (object)employee.Gender.Value : DBNull.Value, SqlDbType.TinyInt),
            MakeParam("@IsActive", employee.IsActive, SqlDbType.Bit),
            // DateOfBirth is required (non-nullable)
            MakeParam("@DateOfBirth", employee.DateOfBirth, SqlDbType.Date),
            MakeParam("@DateOfJoinee", employee.DateOfJoinee ?? (object)DBNull.Value, SqlDbType.Date),
            MakeParam("@CreatedDate", employee.CreatedDate, SqlDbType.DateTime),
            MakeParam("@IsDeleted", employee.IsDeleted, SqlDbType.Bit),
            MakeParam("@DeletedDate", employee.DeletedDate ?? (object)DBNull.Value, SqlDbType.DateTime)
        };

            // Log parameter names & values for debugging (string safe)
            foreach (var p in parameters)
            {
                // avoid logging very large binary/string data in production; this is for debugging
                _logger.LogInformation("SQL PARAM -> {Name} = {Value} (DbType:{DbType})",
                    p.ParameterName, p.Value == DBNull.Value ? "NULL" : p.Value, p.SqlDbType);
            }

            try
            {
                // Call SP - ensure the command text matches your stored procedure signature/order
                var sql = @"EXEC usp_Employee_Insert 
                        @EmployeeCode, @FirstName, @LastName, @CountryId, @StateId, @CityId,
                        @EmailAddress, @MobileNumber, @PanNumber, @PassportNumber, @ProfileImage,
                        @Gender, @IsActive, @DateOfBirth, @DateOfJoinee, @CreatedDate,
                        @IsDeleted, @DeletedDate";

                // Execute and return number of rows affected (or change to FromSqlRaw to get identity)
                var result = _context.Database.ExecuteSqlRaw(sql, parameters.ToArray());

                _logger.LogInformation("ExecuteSqlRaw returned {Result}", result);
                return result;
            }
            catch (SqlException sqlEx)
            {
                // Log SQL exception and all parameter values (string)
                _logger.LogError(sqlEx, "SqlException in Add(). Message: {Message}", sqlEx.Message);

                var paramDump = new List<string>();
                foreach (var p in parameters)
                {
                    var display = p.Value == DBNull.Value ? "NULL" : p.Value.ToString();
                    paramDump.Add($"{p.ParameterName}={display} (DbType:{p.SqlDbType})");
                }
                _logger.LogError("Parameter dump: {Params}", string.Join(", ", paramDump));

                // Re-throw or wrap as needed. We'll throw a new exception containing parameter dump to bubble up.
                throw new InvalidOperationException($"SQL error: {sqlEx.Message}. Params: {string.Join(" | ", paramDump)}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "General exception in Add()");
                throw;
            }
        }

        //    public int Add(EmployeeMaster employee)
        //    {
        //        var parameters = new[]
        //        {
        //    new SqlParameter("@EmployeeCode", employee.EmployeeCode ?? (object)DBNull.Value),
        //    new SqlParameter("@FirstName", employee.FirstName ?? (object)DBNull.Value),
        //    new SqlParameter("@LastName", employee.LastName ?? (object)DBNull.Value),
        //    new SqlParameter("@EmailAddress", employee.EmailAddress ?? (object)DBNull.Value),
        //    new SqlParameter("@MobileNumber", employee.MobileNumber ?? (object)DBNull.Value),
        //    new SqlParameter("@PanNumber", employee.PanNumber ?? (object)DBNull.Value),
        //    new SqlParameter("@PassportNumber", employee.PassportNumber ?? (object)DBNull.Value),

        //    new SqlParameter("@CountryId", employee.CountryId),
        //    new SqlParameter("@StateId", employee.StateId),
        //    new SqlParameter("@CityId", employee.CityId),

        //    new SqlParameter("@DateOfBirth", employee.DateOfBirth),
        //    new SqlParameter("@DateOfJoinee", employee.DateOfJoinee ?? (object)DBNull.Value),

        //    new SqlParameter("@ProfileImage", employee.ProfileImage ?? (object)DBNull.Value),

        //    new SqlParameter("@Gender", employee.Gender ?? (object)DBNull.Value),
        //    new SqlParameter("@IsActive", employee.IsActive),

        //    new SqlParameter("@CreatedDate", employee.CreatedDate),
        //    new SqlParameter("@IsDeleted", employee.IsDeleted),
        //    new SqlParameter("@DeletedDate", employee.DeletedDate ?? (object)DBNull.Value)
        //};

        //        return _context.Database.ExecuteSqlRaw(
        //            @"EXEC usp_Employee_Insert 
        //        @EmployeeCode, @FirstName, @LastName, @EmailAddress, @MobileNumber,
        //        @PanNumber, @PassportNumber, @CountryId, @StateId, @CityId,
        //        @DateOfBirth, @DateOfJoinee, @ProfileImage, @Gender, @IsActive,
        //        @CreatedDate, @IsDeleted, @DeletedDate", parameters);
        //    }


        //public int Add(EmployeeMaster employee)
        //{
        //    // Ensure required dates are valid
        //    var dob = employee.DateOfBirth == default ? DateTime.Now : employee.DateOfBirth;
        //    var created = employee.CreatedDate == default ? DateTime.Now : employee.CreatedDate;

        //    var parameters = new[]
        //    {
        //    new SqlParameter("@EmployeeCode", employee.EmployeeCode ?? (object)DBNull.Value),
        //    new SqlParameter("@FirstName", employee.FirstName ?? (object)DBNull.Value),
        //    new SqlParameter("@LastName", employee.LastName ?? (object)DBNull.Value),
        //    new SqlParameter("@EmailAddress", employee.EmailAddress ?? (object)DBNull.Value),
        //    new SqlParameter("@MobileNumber", employee.MobileNumber ?? (object)DBNull.Value),
        //    new SqlParameter("@PanNumber", employee.PanNumber ?? (object)DBNull.Value),
        //    new SqlParameter("@PassportNumber", employee.PassportNumber ?? (object)DBNull.Value),
        //    new SqlParameter("@CountryId", employee.CountryId),
        //    new SqlParameter("@StateId", employee.StateId),
        //    new SqlParameter("@CityId", employee.CityId),
        //    new SqlParameter("@DateOfBirth", dob),
        //    new SqlParameter("@DateOfJoinee", employee.DateOfJoinee ?? (object)DBNull.Value),
        //    new SqlParameter("@ProfileImage", employee.ProfileImage ?? (object)DBNull.Value),
        //    new SqlParameter("@Gender", employee.Gender ?? (object)DBNull.Value),
        //    new SqlParameter("@IsActive", employee.IsActive),
        //    new SqlParameter("@CreatedDate", created),
        //    new SqlParameter("@IsDeleted", employee.IsDeleted),
        //    new SqlParameter("@DeletedDate", employee.DeletedDate ?? (object)DBNull.Value)
        //};

        //    return _context.Database.ExecuteSqlRaw(
        //        "EXEC usp_Employee_Insert " +
        //        "@EmployeeCode, @FirstName, @LastName, @EmailAddress, @MobileNumber, @PanNumber, @PassportNumber, " +
        //        "@CountryId, @StateId, @CityId, @DateOfBirth, @DateOfJoinee, @ProfileImage, @Gender, " +
        //        "@IsActive, @CreatedDate, @IsDeleted, @DeletedDate",
        //        parameters
        //    );
        //}

        public EmployeeMaster GetById(int id)
        {
            var param = new SqlParameter("@EmployeeId", id);

            return _context.EmployeeMasters
                .FromSqlRaw("EXEC usp_Employee_GetById @EmployeeId", param)
                .AsEnumerable()
                .FirstOrDefault();
        }

        public int Update(EmployeeMaster emp)
        {
            var parameters = new[]
            {
        new SqlParameter("@Row_Id", emp.Row_Id),
        new SqlParameter("@EmployeeCode", emp.EmployeeCode),
        new SqlParameter("@FirstName", emp.FirstName),
        new SqlParameter("@LastName", (object?)emp.LastName ?? DBNull.Value),
        new SqlParameter("@CountryId", emp.CountryId),
        new SqlParameter("@StateId", emp.StateId),
        new SqlParameter("@CityId", emp.CityId),
        new SqlParameter("@EmailAddress", emp.EmailAddress),
        new SqlParameter("@MobileNumber", emp.MobileNumber),
        new SqlParameter("@PanNumber", emp.PanNumber),
        new SqlParameter("@PassportNumber", emp.PassportNumber),
        new SqlParameter("@Gender", (object?)emp.Gender ?? DBNull.Value),
        new SqlParameter("@IsActive", emp.IsActive),
        new SqlParameter("@DateOfBirth", emp.DateOfBirth),
        new SqlParameter("@DateOfJoinee", (object?)emp.DateOfJoinee ?? DBNull.Value),
        new SqlParameter("@ProfileImage", (object?)emp.ProfileImage ?? DBNull.Value)
    };

            return _context.Database.ExecuteSqlRaw(
                "EXEC usp_Employee_Update " +
                "@Row_Id, @EmployeeCode, @FirstName, @LastName, " +
                "@CountryId, @StateId, @CityId, @EmailAddress, " +
                "@MobileNumber, @PanNumber, @PassportNumber, " +
                "@Gender, @IsActive, @DateOfBirth, @DateOfJoinee, @ProfileImage",
                parameters
            );
        }



        //public EmployeeMaster GetById(int id)
        //{
        //    return _context.EmployeeMasters
        //        .FromSqlRaw("EXEC usp_Employee_GetById @Row_Id = {0}", id)
        //        .AsNoTracking()
        //        .FirstOrDefault();
        //}


        //public int Delete(int id)
        //{
        //    var param = new SqlParameter("@Row_Id", id);

        //    return _context.Database.ExecuteSqlRaw("EXEC usp_Employee_Delete @Row_Id", param);
        //}

        public (bool email, bool mobile, bool pan, bool passport) CheckUnique(
        int? rowId,
        string email,
        string mobile,
        string pan,
        string passport)
        {
            var emailParam = new SqlParameter("@EmailAddress", email);
            var mobileParam = new SqlParameter("@MobileNumber", mobile);
            var panParam = new SqlParameter("@PanNumber", pan);
            var passportParam = new SqlParameter("@PassportNumber", passport);
            var idParam = new SqlParameter("@Row_Id", rowId ?? (object)DBNull.Value);

            var emailOut = new SqlParameter("@IsEmailExists", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var mobileOut = new SqlParameter("@IsMobileExists", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var panOut = new SqlParameter("@IsPanExists", SqlDbType.Bit) { Direction = ParameterDirection.Output };
            var passportOut = new SqlParameter("@IsPassportExists", SqlDbType.Bit) { Direction = ParameterDirection.Output };

            _context.Database.ExecuteSqlRaw(
                "EXEC usp_Employee_CheckUnique " +
                "@Row_Id, @EmailAddress, @MobileNumber, @PanNumber, @PassportNumber, " +
                "@IsEmailExists OUTPUT, @IsMobileExists OUTPUT, @IsPanExists OUTPUT, @IsPassportExists OUTPUT",
                idParam, emailParam, mobileParam, panParam, passportParam,
                emailOut, mobileOut, panOut, passportOut
            );

            return (
                Convert.ToBoolean(emailOut.Value),
                Convert.ToBoolean(mobileOut.Value),
                Convert.ToBoolean(panOut.Value),
                Convert.ToBoolean(passportOut.Value)
            );
        }


        public int Delete(int id)
        {
            var param = new SqlParameter("@Row_Id", id);

            return _context.Database.ExecuteSqlRaw(
                "EXEC usp_Employee_Delete @Row_Id",
                param
            );
        }


        public IEnumerable<Country> GetCountry()
        {
            return _context.Countries
                .FromSqlRaw("EXEC dbo.usp_Country_GetAll")
                .ToList();
        }

        public IEnumerable<State> GetStates(int countryId)
        {
            return _context.States
                .FromSqlRaw("EXEC dbo.usp_State_GetByCountry @CountryId = {0}", countryId)
                .ToList();
        }


        public IEnumerable<City> GetCities(int stateId)
        {
            return _context.Cities
                .FromSqlRaw("EXEC dbo.usp_City_GetByState @StateId = {0}", stateId)
                .ToList();
        }
    }
    }
