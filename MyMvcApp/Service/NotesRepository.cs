using System;
using System.Collections.Generic;
using System.Linq;
using MyMvcApp.Models;
namespace MyMvcApp.Service
{
    public class NotesRepository : INotesRepository
    {
        private static List<Note> _notes = new();
        private static int _nextId = 1;

        public List<Note> GetAll()
        {
            return _notes.OrderByDescending(n => n.CreatedAt).ToList();
        }

        public void Add(Note note)
        {
            note.Id = _nextId++;
            note.CreatedAt = DateTime.Now;
            _notes.Add(note);
        }

        public void Update(Note note)
        {
            var existing = _notes.FirstOrDefault(n => n.Id == note.Id);
            if (existing != null)
            {
                existing.Title = note.Title;
                existing.Content = note.Content;
                existing.Priority = note.Priority;
            }
        }

        public void Delete(int id)
        {
            var note = _notes.FirstOrDefault(n => n.Id == id);
            if (note != null)
                _notes.Remove(note);
        }
    }
}