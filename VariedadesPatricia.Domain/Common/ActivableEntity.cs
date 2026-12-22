using VariedadesPatricia.Domain.Exceptions;

namespace VariedadesPatricia.Domain.Common
{
    public abstract class ActivableEntity: AuditableEntity
    {
        public bool IsActive { get; protected set; } = true;

        public void Activate()
        {
            if (IsActive)
                return;

            IsActive = true;
            UpdateTimestamp();
        }

        public void Deactivate()
        {
            if (!IsActive)
                return;

            IsActive = false;
            UpdateTimestamp();
        }
    }
}
