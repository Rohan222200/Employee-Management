using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Core.Models;
using EmployeeManagement.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace EmployeeManagement.UI.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeInterface _employeeRepo;
        private readonly ILogger<EmployeeController> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly EmployeeDbContext _context;

        public EmployeeController(IEmployeeInterface employeeRepo, ILogger<EmployeeController> logger, IWebHostEnvironment environment, EmployeeDbContext context)
        {
            _employeeRepo = employeeRepo;
            _logger = logger;
            _environment = environment;
            _context = context;
        }
        //public IActionResult Index()
        //{
        //    var employees = _employeeRepo.GetAll();
        //    return View(employees);
        //}

        public IActionResult Index()
        {
            var employees = _employeeRepo.GetAll();

            // Handle null just in case
            if (employees == null || !employees.Any())
            {
                ViewBag.Message = "No employees found.";
                employees = new List<Core.Models.EmployeeMaster>();
            }

            return View(employees);
        }

        //[HttpPost, ActionName("Delete")]
        //public IActionResult Delete(int id)
        //{
        //    _employeeRepo.Delete(id);
        //    return RedirectToAction("Index");
        //}

        //[HttpPost]
        //public IActionResult Add(EmployeeMaster employee)
        //{
        //    if (employee == null)
        //        return Json(new { success = false, message = "Employee data is missing." });

        //    var errors = new List<string>();

        //    if (string.IsNullOrWhiteSpace(employee.EmployeeCode))
        //        errors.Add("Employee Code is required.");

        //    if (string.IsNullOrWhiteSpace(employee.FirstName))
        //        errors.Add("First Name is required.");

        //    if (string.IsNullOrWhiteSpace(employee.EmailAddress))
        //        errors.Add("Email Address is required.");

        //    if (employee.CountryId <= 0)
        //        errors.Add("Country must be selected.");

        //    if (employee.StateId <= 0)
        //        errors.Add("State must be selected.");

        //    if (employee.CityId <= 0)
        //        errors.Add("City must be selected.");

        //    if (errors.Any())
        //        return Json(new { success = false, message = "Invalid employee data.", details = errors });

        //    try
        //    {
        //        employee.CreatedDate = DateTime.Now;
        //        employee.IsDeleted = false;

        //        _employeeRepo.Add(employee);

        //        return Json(new { success = true, message = "Employee added successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = ex.Message,
        //            stack = ex.StackTrace // 🔥 for debugging
        //        });
        //    }
        //}

        [HttpPost]
        public IActionResult Add(EmployeeMaster employee, IFormFile ProfileImageFile)
        {
            if (employee == null)
            {
                _logger.LogWarning("Add called with null employee payload.");
                return Json(new { success = false, message = "Employee payload is missing." });
            }

            // Collect validation errors
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(employee.EmployeeCode)) errors.Add("EmployeeCode is required.");
            if (string.IsNullOrWhiteSpace(employee.FirstName)) errors.Add("FirstName is required.");
            if (string.IsNullOrWhiteSpace(employee.EmailAddress)) errors.Add("EmailAddress is required.");

            if (employee.DateOfBirth == default) errors.Add("DateOfBirth is required and must be a valid date.");

            if (employee.CountryId <= 0) errors.Add("CountryId must be selected.");
            if (employee.StateId <= 0) errors.Add("StateId must be selected.");
            if (employee.CityId <= 0) errors.Add("CityId must be selected.");

            if (errors.Any())
            {
                _logger.LogWarning("Validation failed on Add: {Errors}", string.Join("; ", errors));
                return Json(new { success = false, message = "Validation failed.", details = errors });
            }

            // For debugging: return the incoming values 
            var incoming = new Dictionary<string, object>
            {
                ["EmployeeCode"] = employee.EmployeeCode,
                ["FirstName"] = employee.FirstName,
                ["LastName"] = employee.LastName,
                ["EmailAddress"] = employee.EmailAddress,
                ["MobileNumber"] = employee.MobileNumber,
                ["CountryId"] = employee.CountryId,
                ["StateId"] = employee.StateId,
                ["CityId"] = employee.CityId,
                ["DateOfBirth"] = employee.DateOfBirth,
                ["DateOfJoinee"] = employee.DateOfJoinee,
                ["Gender"] = employee.Gender,
                ["IsActive"] = employee.IsActive
            };
            _logger.LogInformation("Add payload: {Payload}", incoming);

            // -------------------------------------------------------------
            //               🔥 PROFILE IMAGE LOGIC ADDED HERE
            // -------------------------------------------------------------
            try
            {
                if (ProfileImageFile != null)
                {
                    if (ProfileImageFile.Length > 200 * 1024)
                        return Json(new { success = false, message = "Image must be less than 200 KB" });

                    string ext = Path.GetExtension(ProfileImageFile.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                        return Json(new { success = false, message = "Only JPG and PNG images are allowed" });

                    string uploadPath = Path.Combine(_environment.WebRootPath, "Uploads", "Employee");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    string uniqueName = $"{Guid.NewGuid()}{ext}";
                    string fullPath = Path.Combine(uploadPath, uniqueName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        ProfileImageFile.CopyTo(stream);
                    }

                    employee.ProfileImage = uniqueName;    // Save only file name in DB
                }
                else
                {
                    employee.ProfileImage = null;
                }

                employee.CreatedDate = DateTime.Now;
                employee.IsDeleted = false;

                int rows = _employeeRepo.Add(employee);

                return Json(new { success = true, message = "Employee added.", rowsAffected = rows });
            }
            catch (InvalidOperationException invEx)
            {
                _logger.LogError(invEx, "Add failed with InvalidOperationException");
                return Json(new { success = false, message = invEx.Message });
            }
            catch (SqlException sqlEx)
            {
                _logger.LogError(sqlEx, "SQL error during Add()");
                return Json(new { success = false, message = sqlEx.Message, detail = sqlEx.Number });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in Add()");
                return Json(new { success = false, message = ex.Message, stack = ex.StackTrace });
            }
        }


        [HttpPost]
        public IActionResult Update(EmployeeMaster employee, IFormFile? ProfileImageFile)
        {
            try
            {
                // Load existing employee
                var dbEmployee = _employeeRepo.GetById(employee.Row_Id);

                if (dbEmployee == null)
                    return Json(new { success = false, message = "Employee not found" });

                string uploadFolder = Path.Combine(_environment.WebRootPath, "Uploads", "Employee");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string newFileName = dbEmployee.ProfileImage; // default = old image

                // -------------------------
                // ✔ If new Image uploaded
                // -------------------------
                if (ProfileImageFile != null)
                {
                    if (ProfileImageFile.Length > 200 * 1024)
                        return Json(new { success = false, message = "Image must be less than 200 KB" });

                    string ext = Path.GetExtension(ProfileImageFile.FileName).ToLower();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                        return Json(new { success = false, message = "Only JPG or PNG allowed" });

                    newFileName = $"{Guid.NewGuid()}{ext}";
                    string newPath = Path.Combine(uploadFolder, newFileName);

                    // Save new file
                    using (var stream = new FileStream(newPath, FileMode.Create))
                    {
                        ProfileImageFile.CopyTo(stream);
                    }

                    // Delete old file if exists
                    if (!string.IsNullOrEmpty(dbEmployee.ProfileImage))
                    {
                        string oldPath = Path.Combine(uploadFolder, dbEmployee.ProfileImage);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                }

                // -------------------------
                // ✔ Assign updated values
                // -------------------------
                dbEmployee.EmployeeCode = employee.EmployeeCode;
                dbEmployee.FirstName = employee.FirstName;
                dbEmployee.LastName = employee.LastName;
                dbEmployee.CountryId = employee.CountryId;
                dbEmployee.StateId = employee.StateId;
                dbEmployee.CityId = employee.CityId;
                dbEmployee.EmailAddress = employee.EmailAddress;
                dbEmployee.MobileNumber = employee.MobileNumber;
                dbEmployee.PanNumber = employee.PanNumber;
                dbEmployee.PassportNumber = employee.PassportNumber;
                dbEmployee.Gender = employee.Gender;
                dbEmployee.IsActive = employee.IsActive;
                dbEmployee.DateOfBirth = employee.DateOfBirth;
                dbEmployee.DateOfJoinee = employee.DateOfJoinee;
                dbEmployee.ProfileImage = newFileName;
                dbEmployee.UpdatedDate = DateTime.Now;

                // -------------------------
                // ✔ Execute update SP
                // -------------------------
                int rows = _employeeRepo.Update(dbEmployee);

                return Json(new { success = true, message = "Employee updated successfully", rowsAffected = rows });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        //[HttpPost]
        //public IActionResult Add(EmployeeMaster employee)
        //{
        //    if (employee == null)
        //    {
        //        _logger.LogWarning("Add called with null employee payload.");
        //        return Json(new { success = false, message = "Employee payload is missing." });
        //    }

        //    // Collect validation errors
        //    var errors = new List<string>();

        //    if (string.IsNullOrWhiteSpace(employee.EmployeeCode)) errors.Add("EmployeeCode is required.");
        //    if (string.IsNullOrWhiteSpace(employee.FirstName)) errors.Add("FirstName is required.");
        //    if (string.IsNullOrWhiteSpace(employee.EmailAddress)) errors.Add("EmailAddress is required.");
        //    // Validate date format presence
        //    if (employee.DateOfBirth == default) errors.Add("DateOfBirth is required and must be a valid date.");
        //    // numeric dropdowns - ensure parsed / bound correctly
        //    if (employee.CountryId <= 0) errors.Add("CountryId must be selected.");
        //    if (employee.StateId <= 0) errors.Add("StateId must be selected.");
        //    if (employee.CityId <= 0) errors.Add("CityId must be selected.");

        //    if (errors.Any())
        //    {
        //        _logger.LogWarning("Validation failed on Add: {Errors}", string.Join("; ", errors));
        //        // Return detailed validation response
        //        return Json(new { success = false, message = "Validation failed.", details = errors });
        //    }

        //    // For debugging: return the incoming values (safe short form)
        //    var incoming = new Dictionary<string, object>
        //    {
        //        ["EmployeeCode"] = employee.EmployeeCode,
        //        ["FirstName"] = employee.FirstName,
        //        ["LastName"] = employee.LastName,
        //        ["EmailAddress"] = employee.EmailAddress,
        //        ["MobileNumber"] = employee.MobileNumber,
        //        ["CountryId"] = employee.CountryId,
        //        ["StateId"] = employee.StateId,
        //        ["CityId"] = employee.CityId,
        //        ["DateOfBirth"] = employee.DateOfBirth,
        //        ["DateOfJoinee"] = employee.DateOfJoinee,
        //        ["Gender"] = employee.Gender,
        //        ["IsActive"] = employee.IsActive
        //    };
        //    _logger.LogInformation("Add payload: {Payload}", incoming);

        //    try
        //    {
        //        int rows = _employeeRepo.Add(employee);
        //        return Json(new { success = true, message = "Employee added.", rowsAffected = rows });
        //    }
        //    catch (InvalidOperationException invEx)
        //    {
        //        // This exception from repository already contains param dump, bubble that back
        //        _logger.LogError(invEx, "Add failed with InvalidOperationException");
        //        return Json(new { success = false, message = invEx.Message });
        //    }
        //    catch (SqlException sqlEx)
        //    {
        //        _logger.LogError(sqlEx, "SQL error during Add()");
        //        return Json(new { success = false, message = sqlEx.Message, detail = sqlEx.Number });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Unhandled exception in Add()");
        //        return Json(new { success = false, message = ex.Message, stack = ex.StackTrace });
        //    }
        //}

        //[HttpGet]
        //public IActionResult GetById(int id)
        //{
        //    var employee = _employeeRepo.GetById(id);

        //    if (employee == null)
        //        return NotFound();

        //    return View(employee);
        //}

        [HttpGet]
        public IActionResult GetById(int id)
        {
            var employee = _employeeRepo.GetById(id);
            if (employee == null)
                return Json(null);

            return Json(employee);
        }


        [HttpPost]
        public JsonResult CheckUnique(int? Row_Id, string EmailAddress, string MobileNumber, string PanNumber, string PassportNumber)
        {
            // When updating, skip validation for the same record
            if (Row_Id.HasValue && Row_Id.Value > 0)
            {
                return Json(new { skipCheck = true });
            }

            // Add validation only for Add
            return Json(new
            {
                emailExists = _context.EmployeeMasters.Any(e => e.EmailAddress == EmailAddress),
                mobileExists = _context.EmployeeMasters.Any(e => e.MobileNumber == MobileNumber),
                panExists = _context.EmployeeMasters.Any(e => e.PanNumber == PanNumber),
                passportExists = _context.EmployeeMasters.Any(e => e.PassportNumber == PassportNumber)
            });
        }



        [HttpPost, ActionName("Delete")]
        public IActionResult Delete(int id)
        {
            _employeeRepo.Delete(id);
            return Json(new { success = true });   // return JSON for AJAX
        }


        [HttpGet]
        public JsonResult GetCountry()
        {
            var countries = _employeeRepo.GetCountry();

            return Json(countries);
        }

        public JsonResult GetStates(int countryId)
        {
            var data = _employeeRepo.GetStates(countryId);
            return Json(data);
        }

        public JsonResult GetCities(int stateId)
        {
            var data = _employeeRepo.GetCities(stateId);
            return Json(data);
        }

        //public IActionResult GetCountry()
        //{
        //    var employees = _employeeRepo.GetCountry();

        //    // Handle null just in case
        //    if (employees == null || !employees.Any())
        //    {
        //        ViewBag.Message = "No employees found.";
        //        employees = new List<Core.Models.Country>();
        //    }

        //    return View(employees);
        //}
    }
}
