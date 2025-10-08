using Microsoft.EntityFrameworkCore;
using Model;
using Repository.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace Repository
{
   public class TaskmanageRepository :ITaskmanage
    {
        private ApplicationDbContext context;
        public TaskmanageRepository(ApplicationDbContext _context)
        {
            context = _context;
        }
        public List<TaskmanageVm> Get()
        {
            try
            {
               // if{ Id != null }
                List<TaskmanageVm> reslist = new List<TaskmanageVm>();
                var list = context.Tasks.ToList();
                foreach (var item in list)
                {
                    reslist.Add(new TaskmanageVm
                    { 
                        Id = item.Id,
                        Description = item.Description,
                        Title = item.Title,
                        IsCompleted=item.IsCompleted
                    });  
                }
                //else (Message="Invailed Id");
                return reslist;

            }
            catch (Exception ex)
            {
            return null;
            }
        }
        public bool Add(TaskmanageVm Tasks)
        {
            Taskmanage str = new Taskmanage
            {
                Title = Tasks.Title,
                Description= Tasks.Description,
                IsCompleted = Tasks.IsCompleted,             
            };
            bool flag = false;
            context.Tasks.Add(str);
            var i = context.SaveChanges();
            flag = i < 1 ? false : true;
            return flag;
        }
        public string Update(TaskmanageVm user)
        {
            try
            {
                bool flag = false;
                var tas = context.Tasks.Where(e => e.Id == user.Id).FirstOrDefault();

                if (tas != null && user.Id == tas.Id)
                {
                    tas.Id = user.Id;
                    tas.Title = user.Title;
                    tas.Description = user.Description;
                    tas.IsCompleted = user.IsCompleted;

                    context.Tasks.Update(tas);
                    var v = context.SaveChanges();
                    flag = v < 1 ? false : true;
                    return "Saved successfully";
                }
                else
                {
                    return "Not Found";
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public string Delete(int Id)
        {
            try
            {
                bool flag = false;
                var str = context.Tasks.Where(e => e.Id == Id).FirstOrDefault();
                if (str != null)
                {
                    context.Tasks.Remove(str);
                    var z = context.SaveChanges();
                    flag = z < 1 ? false : true;
                    return "Delete Succesfully";
                }
                else
                {
                    return "Not Found";
                }
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
