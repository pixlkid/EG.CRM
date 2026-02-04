using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EG.CRM.Tests.Mocks
{
    internal class MockIPluginExecutionContext : IPluginExecutionContext
    {
        public int Stage { get; set; } = 0;

        public IPluginExecutionContext ParentContext { get; set; } = null;

        public int Mode { get; set; } = 0;

        public int IsolationMode { get; set; } = 0;

        public int Depth { get; set; } = 0;

        public string MessageName { get; set; } = String.Empty;

        public string PrimaryEntityName { get; set; } = String.Empty;

        public Guid? RequestId { get; set; } = null;

        public string SecondaryEntityName { get; set; } = String.Empty;

        public ParameterCollection InputParameters { get; set; } = new ParameterCollection();

        public ParameterCollection OutputParameters { get; set; } = new ParameterCollection();

        public ParameterCollection SharedVariables { get; set; } = new ParameterCollection();

        public Guid UserId { get; set; } = Guid.Empty;

        public Guid InitiatingUserId { get; set; } = Guid.Empty;

        public Guid BusinessUnitId { get; set; } = Guid.Empty;

        public Guid OrganizationId { get; set; } = Guid.Empty;

        public string OrganizationName { get; set; } = String.Empty;

        public Guid PrimaryEntityId { get; set; } = Guid.Empty;

        public EntityImageCollection PreEntityImages { get; set; } = new EntityImageCollection();

        public EntityImageCollection PostEntityImages { get; set; } = new EntityImageCollection();

        public EntityReference OwningExtension { get; set; } = new EntityReference();

        public Guid CorrelationId { get; set; } = Guid.Empty;

        public bool IsExecutingOffline { get; set; } = false;

        public bool IsOfflinePlayback { get; set; } = false;

        public bool IsInTransaction { get; set; } = false;

        public Guid OperationId { get; set; } = Guid.Empty;

        public DateTime OperationCreatedOn { get; set; } = DateTime.MinValue;
    }
}
