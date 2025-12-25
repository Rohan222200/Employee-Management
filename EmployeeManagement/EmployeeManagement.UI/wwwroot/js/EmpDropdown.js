$(document).ready(function () {

    loadCountries();
    // Show loader when ANY Ajax request starts
    //$("#loader").show();

    // Hide after 20 seconds
    //setTimeout(function () {
    //    $("#loader").hide();
    //}, 20000);

    $.ajaxSetup({
        timeout: 3000
    });

    $(document).ajaxStart(function () {
        $("#loader").show();
    });

    $(document).ajaxStop(function () {
        $("#loader").hide();
    });

    $(document).ajaxError(function () {
        $("#loader").hide();
    });

    //$("#CountryId").change(function () {
    //    var countryId = $(this).val();
    //    loadStates(countryId);
    //});

    var today = new Date();

    $('.datepicker').datepicker({
        format: "yyyy-mm-dd",
        autoclose: true,
        clearBtn: true,
        endDate: today,
        todayHighlight: true
    });

    $('#employeeTable').DataTable({
        responsive: true,
        pageLength: 10,
        lengthMenu: [5, 10, 25, 50, 100],
        ordering: true,
        searching: true,
        autoWidth: false,

        // Enable export buttons (optional)
        dom: 'Bfrtip',
        buttons: [
            'copy', 'csv', 'excel', 'pdf', 'print'
        ]
    });


    $("#CountryId").on("change", function () {
        var countryId = $(this).val();  // <-- This must get correct value
        console.log("Selected CountryId:", countryId);

        if (countryId) {
            //    loadStates(countryId);
            loadStates(countryId, function () {
                $("#CityId").html('<option value="">-- Select City --</option>'); // reset city
            });
        } else {
            $("#StateId").html('<option value="">-- Select State --</option>');
            $("#CityId").html('<option value="">-- Select City --</option>');
        }
    });

    //$("#StateId").change(function () {
    //    var stateId = $(this).val();
    //    loadCities(stateId);
    //});

    $("#StateId").on("change", function () {
        var stateId = $(this).val();  // <-- Must get correct selected value
        console.log("Selected StateId:", stateId);

        if (stateId) {
            loadCities(stateId);
        } else {
            // Reset City dropdown if no state selected
            $("#CityId").html('<option value="">-- Select City --</option>');
        }
    });

});



//function loadCountries() {
//    $.ajax({
//        url: '/Employee/GetCountry',
//        type: 'GET',
//        success: function (data) {

//            $("#CountryId").empty().append('<option value="">-- Select Country --</option>');

//            $.each(data, function (i, item) {
//                $("#CountryId").append(`<option value="${item.row_Id}">${item.countryName}</option>`);
//            });
//        }
//    });
//}

function loadCountries(callback) {
    $.ajax({
        url: '/Employee/GetCountry',
        type: 'GET',
        success: function (data) {
            var $country = $("#CountryId");
            $country.empty().append('<option value="">-- Select Country --</option>');

            $.each(data, function (i, item) {
                $country.append(`<option value="${item.row_Id}">${item.countryName}</option>`);
            });

            if (callback) callback(); // call callback after loading
        },
        error: function () {
            alert("Error loading countries.");
        }
    });
}


//function loadStates(countryId) {
//    $.ajax({
//        url: '/Employee/GetStates',
//        type: 'GET',
//        data: { countryId: countryId },
//        success: function (data) {
//            $("#StateId").empty().append('<option value="">-- Select State --</option>');
//            $.each(data, function (i, item) {
//                $("#StateId").append(`<option value="${item.row_Id}">${item.stateName}</option>`);
//            });
//        }
//    });
//}

function loadStates(countryId, callback) {
    $.ajax({
        url: '/Employee/GetStates',
        type: 'GET',
        data: { countryId: countryId },
        success: function (data) {
            var $state = $("#StateId");
            $state.empty().append('<option value="">-- Select State --</option>');

            $.each(data, function (i, item) {
                $state.append(`<option value="${item.row_Id}">${item.stateName}</option>`);
            });

            if (callback) callback(); // call callback after loading
        },
        error: function () {
            alert("Error loading states.");
        }
    });
}

//function loadCities(stateId) {
//    $.ajax({
//        url: '/Employee/GetCities',
//        type: 'GET',
//        data: { stateId: stateId },
//        success: function (data) {
//            $("#CityId").empty()
//                .append('<option value="">-- Select City --</option>');

//            $.each(data, function (i, item) {
//                $("#CityId").append(
//                    `<option value="${item.row_Id}">${item.cityName}</option>`
//                );
//            });
//        },
//        error: function () {
//            alert("Error loading cities.");
//        }
//    });
//}

function loadCities(stateId, callback) {
    $.ajax({
        url: '/Employee/GetCities',
        type: 'GET',
        data: { stateId: stateId },
        success: function (data) {
            var $city = $("#CityId");
            $city.empty().append('<option value="">-- Select City --</option>');

            $.each(data, function (i, item) {
                $city.append(`<option value="${item.row_Id}">${item.cityName}</option>`);
            });

            if (callback) callback(); // call callback after loading
        },
        error: function () {
            alert("Error loading cities.");
        }
    });
}

//function loadCities(stateId) {
//    $.ajax({
//        url: '/Employee/GetCities',
//        type: 'GET',
//        data: { stateId: stateId },
//        success: function (data) {
//            $("#CityId").empty().append('<option value="">-- Select City --</option>');
//            $.each(data, function (i, item) {
//                $("#CityId").append(`<option value="${item.RowId}">${item.cityName}</option>`);
//            });
//        }
//    });
//}


$(document).on("click", ".delete-btn", function () {

    let id = $(this).data("id");

    Swal.fire({
        title: "Are you sure?",
        text: "This employee will be marked as deleted.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        cancelButtonColor: "#3085d6",
        confirmButtonText: "Yes, Delete",
        cancelButtonText: "Cancel"
    }).then((result) => {

        if (result.isConfirmed) {

            $.ajax({
                url: '/Employee/Delete',
                type: 'POST',
                data: { id: id },

                success: function (result) {
                    if (result.success) {

                        showToast("Success", "Employee deleted successfully!", "success");

                        $("button[data-id='" + id + "']")
                            .closest("tr")
                            .fadeOut(300, function () { $(this).remove(); });
                    }
                    else {
                        showToast("Error", "Unable to delete employee.", "error");
                    }
                },

                error: function () {
                    showToast("Error", "Something went wrong.", "error");
                }
            });
        }
    });

});


function showToast(title, message, type) {

    let bgClass = "bg-primary";
    if (type === "success") bgClass = "bg-success";
    if (type === "error") bgClass = "bg-danger";
    if (type === "warning") bgClass = "bg-warning text-dark";

    $("#toastMsg").removeClass().addClass("toast text-white " + bgClass);
    $("#toastTitle").text(title);
    $("#toastBody").text(message);

    let toast = new bootstrap.Toast(document.getElementById('toastMsg'), {
        delay: 3000
    });
    toast.show();
}



function validateEmployeeForm() {
    let empCode = $("#EmployeeCode").val().trim();
    let firstName = $("#FirstName").val().trim();
    let lastName = $("#LastName").val().trim();
    let email = $("#EmailAddress").val().trim();
    let mobile = $("#MobileNumber").val().trim();
    let countryId = $("#CountryId").val();
    let stateId = $("#StateId").val();
    let cityId = $("#CityId").val();
    let dob = $("#DateOfBirth").val().trim();
    let doj = $("#DateOfJoinee").val().trim();
    let pan = $("#PanNumber").val().trim().toUpperCase();
    let passport = $("#PassportNumber").val().trim().toUpperCase();
    let gender = $("#Gender").val();
    let isActive = $("#IsActive").val();
    let profileFile = $("#ProfileImageFile")[0].files[0];

    let today = new Date();
    today.setHours(0, 0, 0, 0);

    // Required fields
    if (!empCode || !firstName || !email || !mobile ||
        !countryId || !stateId || !cityId) {
        showToast("Please fill all required fields!", "error");
        return false;
    }

    // Email validation
    let emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(email)) {
        showToast("Invalid Email Address!", "error");
        return false;
    }

    // Mobile validation – must be 10 digits
    if (!/^\d{10}$/.test(mobile)) {
        showToast("Invalid Mobile Number!", "error");
        return false;
    }

    // DOB < Today
    if (dob && new Date(dob) >= today) {
        showToast("Date of Birth must be less than today!", "error");
        return false;
    }

    // DOJ < Today
    if (doj && new Date(doj) >= today) {
        showToast("Date of Joinee must be less than today!", "error");
        return false;
    }

    // PAN validation (ABCDE1234F)
    if (pan && !/^[A-Z]{5}[0-9]{4}[A-Z]$/.test(pan)) {
        showToast("Invalid PAN Number!", "error");
        return false;
    }

    // Passport validation (8 or 9 uppercase ALPHANUMERIC)
    if (passport && !/^[A-Z0-9]{8,9}$/.test(passport)) {
        showToast("Invalid Passport Number!", "error");
        return false;
    }

    // Profile Image validation
    if (profileFile) {
        let allowedTypes = ["image/jpeg", "image/png"];
        if (!allowedTypes.includes(profileFile.type)) {
            showToast("Profile Image must be JPG or PNG!", "error");
            return false;
        }
        if (profileFile.size > 200 * 1024) {
            showToast("Profile Image size must be less than 200 KB!", "error");
            return false;
        }
    }

    /* ---------------------------------------------------
       🔥 UNIQUE CHECK (EMAIL, MOBILE, PAN, PASSPORT)
    --------------------------------------------------- */
    let isUnique = false;

    let rowId = $("#Row_Id").val(); // will be empty on Add, filled on Edit

    $.ajax({
        url: "/Employee/CheckUnique",
        type: "POST",
        async: false,
        data: {
            Row_Id: rowId,               // <-- NEW
            EmailAddress: email,
            MobileNumber: mobile,
            PanNumber: pan,
            PassportNumber: passport
        },
        success: function (response) {
            if (response.skipCheck) {
                isUnique = true;
                return;
            }

            if (response.emailExists) {
                showToast("Email already exists!", "error");
                isUnique = false;
            }
            else if (response.mobileExists) {
                showToast("Mobile Number already exists!", "error");
                isUnique = false;
            }
            else if (response.panExists) {
                showToast("PAN Number already exists!", "error");
                isUnique = false;
            }
            else if (response.passportExists) {
                showToast("Passport Number already exists!", "error");
                isUnique = false;
            }
            else {
                isUnique = true;
            }
        }
    });


    return isUnique;
}


$("#employeeForm").submit(function (e) {
    e.preventDefault();

    if (!validateEmployeeForm()) return; // stop if validation fails

    let formData = new FormData(this);
    let url = $("#btnSave").text() === "Update" ? "/Employee/Update" : "/Employee/Add";

    $.ajax({
        url: url,
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        success: function (res) {
            if (res.success) {
                showToast(res.message, "success");
                $("#employeeModal").modal("hide");
               
            } else {
                showToast(res.message, "error");
            }
        }
    });
});


//$("#employeeForm").submit(function (e) {
//    e.preventDefault();

//    let pan = $("#PanNumber").val().trim();
//    let passport = $("#PassportNumber").val().trim();

//    // PAN validation (India PAN format: 5 letters + 4 digits + 1 letter, total 10 chars)
//    let panRegex = /^[A-Z]{5}[0-9]{4}[A-Z]{1}$/i;
//    if (pan.length !== 10 || !panRegex.test(pan)) {
//        showToast("Invalid PAN Number. Must be 10 characters (e.g., ABCDE1234F).", "error");
//        return;
//    }

//    // Passport validation (India passport: 8 chars, 1 letter + 7 digits, example: A1234567)
//    let passportRegex = /^[A-Z]{1}[0-9]{7}$/i;
//    if (passport.length !== 8 || !passportRegex.test(passport)) {
//        showToast("Invalid Passport Number. Must be 8 characters (e.g., A1234567).", "error");
//        return;
//    }

//    let formData = new FormData(this);

//    let url = $("#btnSave").text() === "Update"
//        ? "/Employee/Update"
//        : "/Employee/Add";

//    $.ajax({
//        url: url,
//        type: "POST",
//        data: formData,
//        contentType: false,
//        processData: false,
//        success: function (res) {
//            if (res.success) {
//                showToast(res.message, "success");
//                $("#employeeModal").modal("hide");
//            } else {
//                showToast(res.message, "error");
//            }
//        }
//    });
//});



//$(document).on("click", ".edit-btn", function () {
//    let id = $(this).data("id");

//    $.ajax({
//        url: "/Employee/GetById",
//        type: "GET",
//        data: { id: id },
//        success: function (emp) {

//            if (!emp) {
//                showToast("Employee not found", "error");
//                return;
//            }

//            // Change title & button
//            $("#modalTitle").text("Edit Employee");
//            $("#btnSave").text("Update");
//            $("#employeeModal").modal("show");

//            // Fill fields
//            $("#Row_Id").val(emp.row_Id);
//            $("#EmployeeCode").val(emp.employeeCode);
//            $("#FirstName").val(emp.firstName);
//            $("#LastName").val(emp.lastName);
//            $("#EmailAddress").val(emp.emailAddress);
//            $("#MobileNumber").val(emp.mobileNumber);
//            $("#PanNumber").val(emp.panNumber);
//            $("#PassportNumber").val(emp.passportNumber);
//            $("#Gender").val(emp.gender);
//            $("#IsActive").val(emp.isActive.toString());

//            $("#DateOfBirth").val(emp.dateOfBirth ? emp.dateOfBirth.split('T')[0] : "");
//            $("#DateOfJoinee").val(emp.dateOfJoinee ? emp.dateOfJoinee.split('T')[0] : "");

//            // Dropdowns (load first then select)
//            LoadCountries(() => $("#CountryId").val(emp.countryId));
//            LoadStates(emp.countryId, () => $("#StateId").val(emp.stateId));
//            LoadCities(emp.stateId, () => $("#CityId").val(emp.cityId));

//            // Clear previous file
//            $("#ProfileImageFile").val("");
//        },
//        error: function () {
//            showToast("Failed to load employee.", "error");
//        }
//    });
//});

$(document).on("click", "#btnClose", function () {
    // Clear all input fields
    $("#employeeForm").trigger("reset");

    // Clear hidden field
    $("#Row_Id").val("");

    // Reset dropdowns
    $("#CountryId").val("").change();
    $("#StateId").html('<option value="">-- Select State --</option>');
    $("#CityId").html('<option value="">-- Select City --</option>');

    // Hide profile image preview
    $("#imagePreview").attr("src", "").hide();

    // Clear file input
    $("#ProfileImageFile").val("");
});


//    // Profile image preview
//    if (emp.profileImage) {
//        $("#imagePreview").attr("src", "/Uploads/Employee/" + emp.profileImage).show();
//    } else {
//        $("#imagePreview").hide();
//    }

//    $("#ProfileImageFile").val("");
//})


$(document).on("click", ".edit-btn", function () {
    let id = $(this).data("id");

    $.ajax({
        url: "/Employee/GetById",
        type: "GET",
        data: { id: id },
        success: function (emp) {
            if (!emp) {
                showToast("Employee not found", "error");
                return;
            }

            $("#modalTitle").text("Edit Employee");
            $("#btnSave").text("Update");
            $("#employeeModal").modal("show");

            $("#Row_Id").val(emp.row_Id);
            $("#EmployeeCode").val(emp.employeeCode);
            $("#FirstName").val(emp.firstName);
            $("#LastName").val(emp.lastName);
            $("#EmailAddress").val(emp.emailAddress);
            $("#MobileNumber").val(emp.mobileNumber);
            $("#PanNumber").val(emp.panNumber);
            $("#PassportNumber").val(emp.passportNumber);
            $("#Gender").val(emp.gender);
            $("#IsActive").val(emp.isActive.toString());
            $("#DateOfBirth").val(emp.dateOfBirth ? emp.dateOfBirth.split('T')[0] : "");
            $("#DateOfJoinee").val(emp.dateOfJoinee ? emp.dateOfJoinee.split('T')[0] : "");
            //$("#CountryId").val(emp.countryId);
            //$("#StateId").val(emp.stateId);
            //$("#CityId").val(emp.cityId);
            loadCountries(function () {
                $("#CountryId").val(emp.countryId).change();
                loadStates(emp.countryId, function () {
                    $("#StateId").val(emp.stateId).change();
                    loadCities(emp.stateId, function () {
                        $("#CityId").val(emp.cityId);
                    });
                });
            });

            // Profile image display
            if (emp.profileImage) {
                // Show the file name instead of image
                $("#profileFileName").text(emp.profileImage);
                $("#ProfileImageFile").val(emp.profileImage);
            } else {
                $("#profileFileName").text("No file chosen");
            }

            // Keep the file input empty for security reasons
            $("#ProfileImageFile").val("");

            // Profile image preview
            //if (emp.profileImage) {
            //    $("#imagePreview").attr("src", "/Uploads/Employee/" + emp.profileImage).show();
            //} else {
            //    $("#imagePreview").hide();
            //}

            //$("#ProfileImageFile").val("");

            console.log(emp.countryId, emp.stateId, emp.cityId, emp.profileImage);
        },
        error: function () {
            showToast("Failed to load employee.", "error");
        }
    });
});






//$("#btnSave").on("click", function (e) {
//    e.preventDefault();

//    var formData = $("#employeeForm").serialize();

//    $.ajax({
//        url: "/Employee/Add",
//        type: "POST",
//        data: formData,
//        success: function (result) {
//            console.log("AJAX Success:", result);
//            if (!result.success) {
//                console.error("Server returned failure:", result);
//                if (result.details) {
//                    result.details.forEach(d => showToast(d, "error"));
//                } else {
//                    showToast(result.message, "error");
//                }
//            } else {
//                showToast(result.message, "success");
//                $("#employeeModal").modal("hide");
//                $("#employeeForm")[0].reset();
//            }
//        },
//        error: function (xhr, status, err) {
//            // If controller returned JSON with parameter dump, show it in console
//            console.error("AJAX error", status, err);
//            console.error(xhr.responseText);
//            showToast("Server error. See console for details.", "error");
//        }
//    });

//});


//$("#btnSave").on("click", function (e) {
//    e.preventDefault();

//    let form = $("#employeeForm")[0];
//    let formData = new FormData(form);

//    $.ajax({
//        url: "/Employee/Add",
//        type: "POST",
//        data: formData,
//        processData: false,
//        contentType: false,
//        success: function (result) {
//            console.log("AJAX Success:", result);

//            if (!result.success) {
//                console.error("Server returned failure:", result);
//                showToast(result.message, "error");
//                return;
//            }

//            showToast(result.message, "success");
//            $("#employeeModal").modal("hide");
//            $("#employeeForm")[0].reset();
//        },
//        error: function (xhr) {
//            console.error("AJAX error:", xhr.responseText);
//            showToast("Server error. Check console.", "error");
//        }
//    });
//});


//$("#employeeForm").submit(function (e) {
//    e.preventDefault();

//    // Basic validations
//    let employeeCode = $("#EmployeeCode").val().trim();
//    let firstName = $("#FirstName").val().trim();
//    let lastName = $("#LastName").val().trim();
//    let email = $("#EmailAddress").val().trim();
//    let mobile = $("#MobileNumber").val().trim();
//    let pan = $("#PanNumber").val().trim().toUpperCase();
//    let passport = $("#PassportNumber").val().trim().toUpperCase();
//    let dob = $("#DateOfBirth").val();
//    let doj = $("#DateOfJoinee").val();
//    let countryId = $("#CountryId").val();
//    let stateId = $("#StateId").val();
//    let cityId = $("#CityId").val();
//    let gender = $("#Gender").val();
//    let isActive = $("#IsActive").val();
//    let profileFile = $("#ProfileImageFile")[0].files[0];

//    // Required fields
//    if (!employeeCode || !firstName || !email || !mobile || !countryId || !stateId || !cityId || !dob || !doj || !gender || !isActive) {
//        showToast("Please fill all required fields!", "error");
//        return;
//    }

//    // Validate email
//    let emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
//    if (!emailRegex.test(email)) {
//        showToast("Invalid email address!", "error");
//        return;
//    }

//    // Validate mobile (10 digits)
//    if (!/^\d{10}$/.test(mobile)) {
//        showToast("Mobile number must be 10 digits!", "error");
//        return;
//    }

//    // Validate PAN (example format: 5 letters, 4 digits, 1 letter)
//    if (pan && !/^[A-Z]{5}[0-9]{4}[A-Z]{1}$/.test(pan)) {
//        showToast("Invalid PAN Number!", "error");
//        return;
//    }

//    // Validate Passport (example format: alphanumeric, 8-9 chars)
//    if (passport && !/^[A-Z0-9]{8,9}$/.test(passport)) {
//        showToast("Invalid Passport Number!", "error");
//        return;
//    }

//    // Validate dates < today
//    let today = new Date();
//    if (dob && new Date(dob) >= today) {
//        showToast("Date of Birth must be less than today!", "error");
//        return;
//    }
//    if (doj && new Date(doj) > today) {
//        showToast("Date of Joinee must be less than today!", "error");
//        return;
//    }

//    // Validate profile image
//    if (profileFile) {
//        let allowedTypes = ["image/jpeg", "image/png"];
//        if (!allowedTypes.includes(profileFile.type)) {
//            showToast("Profile image must be JPG or PNG!", "error");
//            return;
//        }
//        if (profileFile.size > 200 * 1024) { // 200 KB
//            showToast("Profile image size must be less than 200 KB!", "error");
//            return;
//        }
//    }

//    // Convert PAN and Passport to uppercase before sending
//    $("#PanNumber").val(pan);
//    $("#PassportNumber").val(passport);

//    // Check uniqueness via AJAX (email, mobile, PAN, passport)
//    $.ajax({
//        url: "/Employee",
//        type: "GET",
//        data: {
//            rowId: $("#Row_Id").val(),
//            email: email,
//            mobile: mobile,
//            pan: pan,
//            passport: passport
//        },
//        success: function (res) {
//            if (!res.success) {
//                showToast(res.message, "error");
//                return;
//            }

//            // Proceed with form submit
//            let formData = new FormData($("#employeeForm")[0]);
//            let url = $("#btnSave").text() === "Update" ? "/Employee/Update" : "/Employee/Add";

//            $.ajax({
//                url: url,
//                type: "POST",
//                data: formData,
//                contentType: false,
//                processData: false,
//                success: function (res) {
//                    if (res.success) {
//                        showToast(res.message, "success");
//                        $("#employeeModal").modal("hide");

//                        // Update DataTable without reload
//                        let table = $('#employeeTable').DataTable();
//                        table.ajax.reload(null, false); // reload without resetting page
//                    } else {
//                        showToast(res.message, "error");
//                    }
//                }
//            });

//        }
//    });

//});

