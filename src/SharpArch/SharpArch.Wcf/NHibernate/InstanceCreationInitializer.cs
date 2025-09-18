using System.Collections.Generic;
using CoreWCF.Dispatcher;
using CoreWCF.Channels;
using CoreWCF;
using CoreWCF.Description;

namespace SharpArch.Wcf.NHibernate
{
    internal class InstanceCreationInitializer
    {
        public void Initialize(InstanceContext instanceContext, Message message)
        {
            if (instanceContext != null)
            {
                SessionInstanceExtension extension = instanceContext.Extensions.Find<SessionInstanceExtension>();
                if (extension == null)
                {
                    extension = new SessionInstanceExtension();
                    ((IExtension<InstanceContext>)extension).Attach(instanceContext);
                }
            }
        }
    }
}
