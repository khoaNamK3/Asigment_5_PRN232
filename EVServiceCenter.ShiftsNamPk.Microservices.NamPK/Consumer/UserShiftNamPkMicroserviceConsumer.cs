using EVServiceCenter.BusinessObject.Shared.Models.NamPK;
using MassTransit;

namespace EVServiceCenter.ShiftsNamPk.Microservices.NamPK.Consumer
{
    public class UserShiftNamPkMicroserviceConsumer : IConsumer<UserShiftsNamPk>
    {
        private readonly ILogger<UserShiftNamPkMicroserviceConsumer> _logger;

        public UserShiftNamPkMicroserviceConsumer(ILogger<UserShiftNamPkMicroserviceConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<UserShiftsNamPk> context)
        {
            var receiveData = context.Message;

            var receiveDataJsonString = System.Text.Json.JsonSerializer.Serialize(receiveData);

            var logMessage = string.Format("UserShiftsNamPk {0} has been received from the queue at {1}.", receiveDataJsonString, DateTime.Now);
            _logger.LogInformation(logMessage);
        }
    }
}
