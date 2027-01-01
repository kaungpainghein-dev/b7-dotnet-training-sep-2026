using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestBogus.Models;

[Table("tb_student", Schema = "dbo")]
public class Student
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("student_name", TypeName = "varchar(50)")]
    public string StudentName { get; set; } = string.Empty;
}

