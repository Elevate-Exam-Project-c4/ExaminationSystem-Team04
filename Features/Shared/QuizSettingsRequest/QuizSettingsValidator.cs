using exam_system.Common.Interfaces;
using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace exam_system.Features.Shared.QuizSettingsRequest
{
    
   
    public class QuizSettingsValidator<T> :AbstractValidator<T> where T : IQuizSettings
    {
        
    }



}
