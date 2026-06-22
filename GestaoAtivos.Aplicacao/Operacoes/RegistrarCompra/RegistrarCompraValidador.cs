using FluentValidation;

namespace GestaoAtivos.Aplicacao.Operacoes.RegistrarCompra;

public class RegistrarCompraValidador : AbstractValidator<RegistrarCompraComando>
{
    public RegistrarCompraValidador()
    {
        RuleFor(x => x.AtivoId)
            .NotEmpty().WithMessage("O ativo é obrigatório.");

        RuleFor(x => x.Data)
            .NotEmpty().WithMessage("A data da compra é obrigatória.");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("A quantidade deve ser maior que zero.");

        RuleFor(x => x.PrecoUnitario)
            .GreaterThan(0).WithMessage("O preço unitário deve ser maior que zero.");
    }
}
