using EmployeeManagement.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Core.Interfaces
{
    public interface IEmployeeInterface
    {
        public int Add(EmployeeMaster employee);
        public int Update(EmployeeMaster employee);
        int Delete(int id);
        EmployeeMaster GetById(int id);
        IEnumerable<EmployeeMaster> GetAll();

        IEnumerable<Country> GetCountry();
        IEnumerable<State> GetStates(int countryId);
        IEnumerable<City> GetCities(int stateId);

        (bool email, bool mobile, bool pan, bool passport) CheckUnique(
    int? rowId,
    string email,
    string mobile,
    string pan,
    string passport);

    }
}
