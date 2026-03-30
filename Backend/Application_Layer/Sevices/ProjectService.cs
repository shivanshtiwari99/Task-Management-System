using Application_Layer.DTOs;
using Application_Layer.Interface;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Sevices
{
    public class ProjectService
    {
        private readonly IProjectRepository _repo;

        public ProjectService(IProjectRepository repo)
        {
            _repo = repo;
        }

        public int AddProject(ProjectCreateDTO project)
        {
            string filePath = "";

            if (project.File != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProjectFiles");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(project.File.FileName);

                var fullPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    project.File.CopyTo(stream);
                }

                filePath = "/ProjectFiles/" + fileName;
            }

            project.P_FilePath = filePath;

            return _repo.AddProject(project);
        }
        public int UpdateProject(ProjectUpdateDTO project)
        {
            string filePath = project.P_FilePath;

            if (project.File != null)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ProjectFiles");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(project.File.FileName);

                var fullPath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    project.File.CopyTo(stream);
                }

                filePath = "/ProjectFiles/" + fileName;
            }

            project.P_FilePath = filePath;

            return _repo.UpdateProject(project);
        }
        public List<ProjectListDTO> GetAllProjects()
        {
            return _repo.GetAllProjects();
        }
        public int DeleteProject(int id)
        {
            return _repo.DeleteProject(id);
        }
    }
}
