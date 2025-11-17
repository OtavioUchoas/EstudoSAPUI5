using EstudoSAPUI5.Application.Dtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudoSAPUI5.Application.Validator;
public class ValidarLogin : AbstractValidator<CadastroDto>
{
    public ValidarLogin()
    {
        RuleFor(login => login.Email).NotEmpty().NotNull().WithMessage("O campo e-mail não pode estar vazio.");
        RuleFor(login => login.Email).EmailAddress().WithMessage("O campo e-mail não é valido.");
        RuleFor(login => login.Email).EmailAddress().MaximumLength(80).WithMessage("O campo email não pode ser maior que 80 caracteres.");
        RuleFor(login => login.Password).NotEmpty().NotNull().WithMessage("O campo senha não pode ser vazio.");
        RuleFor(login => login.Password).MinimumLength(8).WithMessage("A senha precisa ter no minímo 8 caracteres.");
        RuleFor(login => login.Password).MaximumLength(30).WithMessage("A senha precisa ter no máximo 30 caracteres.");
        RuleFor(login => login.Username).NotEmpty().NotNull().WithMessage("O campo username não pode ser vazio.");
        RuleFor(login => login.Username).MaximumLength(30).WithMessage("O campo username pode ter no maximo 30 caracteres.");
    }
}
