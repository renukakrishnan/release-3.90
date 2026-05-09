using FluentValidation;
using FluentValidation.Validators;
using Nop.Services.Catalog;

namespace Nop.Web.Framework.Validators
{
    public class DecimalPropertyValidator<T> : PropertyValidator<T, decimal>
    {
        private readonly decimal _maxValue;

        public override string Name => "DecimalPropertyValidator";

        public override bool IsValid(ValidationContext<T> context, decimal value)
        {
            return RoundingHelper.RoundPrice(value) < _maxValue;
        }

        public DecimalPropertyValidator(decimal maxValue)
        {
            this._maxValue = maxValue;
        }

        protected override string GetDefaultMessageTemplate(string errorCode)
        {
            return "Decimal value is out of range";
        }
    }
}
