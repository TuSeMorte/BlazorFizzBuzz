using System.ComponentModel.DataAnnotations;
namespace BlazorFizzBuzz.Models
{
    public class FizzBuzzModel
    {
        [Required(ErrorMessage = "Please enter a Fizz Value")]
        [Range(1, 100, ErrorMessage = "Please enter a fizz value between 1-100")]
        public int FizzValue { get; set; } = 3;
        [Required(ErrorMessage = "Please enter a Buzz Value")]
        [Range(1, 100, ErrorMessage = "Please enter a buzz value between 1-100")]
        public int BuzzValue { get; set; } = 5;
        [Required(ErrorMessage = "Please enter a Stop Value")]
        [Range(1, 100, ErrorMessage = "Please enter a stop value between 1-1000")]
        public int StopValue { get; set; } = 100;

    }
}
