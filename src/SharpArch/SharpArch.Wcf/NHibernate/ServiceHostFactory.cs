using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreWCF;

namespace SharpArch.Wcf.NHibernate
{
    // Simplified ServiceHostFactory that works with CoreWCF
    // without depending on the removed System.ServiceModel.Activation namespace
    public class ServiceHostFactory
    {
        public virtual ServiceHost CreateServiceHost(Type serviceType, Uri[] baseAddresses) {
            return new ServiceHost(serviceType, baseAddresses);
        }
    }
}
