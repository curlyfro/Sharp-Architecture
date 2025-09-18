using CoreWCF.Dispatcher;
using CoreWCF.Description;
using CoreWCF;
using System.Collections.ObjectModel;
using CoreWCF.Channels;

namespace SharpArch.Wcf.NHibernate
{
    internal class ServiceBehavior : IServiceBehavior
    {
        public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase) {
            foreach (ChannelDispatcherBase channelDispatcherBase in serviceHostBase.ChannelDispatchers) {
                ChannelDispatcher channelDispatcher = channelDispatcherBase as ChannelDispatcher;
                if (channelDispatcher != null) {
                    foreach (EndpointDispatcher endpointDispatcher in channelDispatcher.Endpoints) {
                        endpointDispatcher.DispatchRuntime.InstanceProvider = new ServiceLocatorInstanceProvider(serviceDescription.ServiceType);
                        // InstanceContextInitializers is not available in CoreWCF
                        // Initialization will need to be handled differently in CoreWCF
                        endpointDispatcher.DispatchRuntime.MessageInspectors.Add((IDispatchMessageInspector)new DispatchMessageInspector());
                    }
                }
            }
        }

        public void AddBindingParameters(
            ServiceDescription serviceDescription,
            ServiceHostBase serviceHostBase,
            Collection<ServiceEndpoint> endpoints,
            BindingParameterCollection bindingParameters) {
        }

        public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase) { }
    }
}
