using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace Repository.Services
{
    public interface ITaskmanage
    {
        public List<TaskmanageVm> Get();
        public bool Add(TaskmanageVm Tasks);
        public string Update(TaskmanageVm Tasks);
        public string Delete(int Id);
    }
}
