using FluentValidation;
using TaskManagementDemo.DTOs;

namespace TaskManagementDemo.Validators
{
    public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
    {
        public CreateTaskValidator()
        {
            RuleFor(t => t.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(100);

            RuleFor(t => t.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(500);

            RuleFor(t => t.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future");
        }
    }

    public class UpdateTaskValidator : AbstractValidator<UpdateTaskDto>
    {
        public UpdateTaskValidator()
        {
            RuleFor(t => t.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(100);

            RuleFor(t => t.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(500);

            RuleFor(t => t.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future");
        }
    }
}
