using System.Collections.Generic;
using MyMvcApp.Models;
namespace MyMvcApp.Service
{
    public interface INotesRepository
    {
        List<Note> GetAll();
        void Add(Note note);
        void Update(Note note);
        void Delete(int id);
    }
}