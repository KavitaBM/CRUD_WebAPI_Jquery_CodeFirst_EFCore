using CRUD_WebAPI_Jquery_CodeFirst_EFCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_WebAPI_Jquery_CodeFirst_EFCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        EmpContext context;
        public EmpController(EmpContext context)
        {
            this.context = context;
        }
        public List<EmpModel> Get(string str)
        {
            List<EmpModel> obj=context.Employee.Where(n=>n.Name.Contains(str)).ToList();
            return obj;
        }
        [HttpPost]
        public string Post([FromForm]EmpModel emp)
        {
            context.Employee.Add(emp);
            context.SaveChanges();
            return "Inserted Successfully";
        }
        [HttpPut]
        public string Put([FromForm]EmpModel emp)
        {
            EmpModel e = context.Employee.Where(temp => temp.Id == emp.Id).FirstOrDefault();
            e.Name = emp.Name;
            e.City = emp.City;
            e.Address = emp.Address;
            context.SaveChanges();
            return "Updated Successfully";
        }
        [HttpDelete]
        public string Delete(int eno)
        {
            EmpModel e = context.Employee.Where(temp=>temp.Id==eno).FirstOrDefault();
            context.Employee.Remove(e);
            context.SaveChanges();
            return "Deleted Successfully";
        }
    }
}
