using MedSoftware.Common;

namespace MedSoftware.Pipelines.Appointments
{
    public sealed class AppointmentCreatePipeline
    {
        private readonly IEnumerable<IAppointmentCreateFilter> _filters;

        public AppointmentCreatePipeline(IEnumerable<IAppointmentCreateFilter> filters)
        {
            _filters = filters;
        }

        public async Task<Result> ExecuteAsync(AppointmentCreatePipelineContext context, CancellationToken cancellationToken = default)
        {
            foreach(var filter in _filters)
            {
                var result = await filter.ExecuteAsync(context, cancellationToken);
                if (!result.IsSuccess)
                    return result;
            }

            return Result.Success();
        }
    }
}
