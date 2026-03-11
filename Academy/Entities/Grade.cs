using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Entities;

    public class Grade
    {
        public int Id { get; set; }

        [Required, Range(1, 12)]
        public int Value { get; set; }

        [Required]
        public DateTime DateAssigned { get; set; } = DateTime.Now;

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;
    }
