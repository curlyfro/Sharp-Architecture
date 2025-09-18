#if NET8_0 // The ServiceHost class isn't available in .NET 8.0 WCF client libraries
using System;

namespace SharpArch.Wcf.NHibernate
{
    // This is a placeholder implementation that needs to be completed
    // when migrating to CoreWCF or alternative hosting mechanism
    public class ServiceHost
    {
        public ServiceHost(Type serviceType, Uri[] baseAddresses) {
throw new PlatformNotSupportedException("WCF ServiceHost is not supported in .NET 8.0. Consider using CoreWCF or gRPC.");
        }

        protected virtual void OnOpening() {
throw new PlatformNotSupportedException("WCF ServiceHost is not supported in .NET 8.0. Consider using CoreWCF or gRPC.");
        }
    }
}
#else
using System.ServiceModel;
using System;

namespace SharpArch.Wcf.NHibernate
{
    public class ServiceHost : System.ServiceModel.ServiceHost
    {
        public ServiceHost(Type serviceType, Uri[] baseAddresses)
            : base(serviceType, baseAddresses) {
        }

        protected override void OnOpening() {
            Description.Behaviors.Add(new ServiceBehavior());
            base.OnOpening();
        }
    }
}
#endif
