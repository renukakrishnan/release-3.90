using System;
using FluentValidation;
using Nop.Core.Infrastructure;

namespace Nop.Web.Framework
{
    /// <summary>
    /// Validator factory that resolves validators from the DI container.
    /// In FluentValidation 11+, AttributedValidatorFactory is no longer available.
    /// Validators should be registered with DI and resolved via IServiceProvider.
    /// </summary>
    public class NopValidatorFactory : IValidatorFactory
    {
        public IValidator<T> GetValidator<T>()
        {
            return (IValidator<T>)GetValidator(typeof(T));
        }

        public IValidator GetValidator(Type type)
        {
            if (type == null)
                return null;

            var validatorType = typeof(IValidator<>).MakeGenericType(type);
            try
            {
                var instance = EngineContext.Current.ContainerManager.ResolveUnregistered(validatorType);
                return instance as IValidator;
            }
            catch
            {
                return null;
            }
        }
    }
}
