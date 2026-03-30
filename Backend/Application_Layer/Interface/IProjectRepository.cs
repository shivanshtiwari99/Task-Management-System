using Application_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Interface
{
    public interface IProjectRepository
    {
        int AddProject(ProjectCreateDTO project);
        int UpdateProject(ProjectUpdateDTO project);
        List<ProjectListDTO> GetAllProjects();
        int DeleteProject(int id);
    }
}
