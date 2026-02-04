using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EG.CRM.Tests.Mocks
{
    internal class MockIOrganizationService : IOrganizationService
    {
        public void Associate(string entityName, Guid entityId, Relationship relationship, EntityReferenceCollection relatedEntities)
        {
            return;
        }

        public Guid Create(Entity entity)
        {
            return Guid.NewGuid();
        }

        public void Delete(string entityName, Guid id)
        {
            return;
        }

        public void Disassociate(string entityName, Guid entityId, Relationship relationship, EntityReferenceCollection relatedEntities)
        {
            return;
        }

        public OrganizationResponse Execute(OrganizationRequest request)
        {
            return new OrganizationResponse();
        }

        public Entity Retrieve(string entityName, Guid id, ColumnSet columnSet)
        {
            // mock the entity and record id retrieved
            Entity entity = new Entity(entityName) 
            { 
                [$"{entityName}id"] = id 
            };

            // mock the columns
            if (columnSet != null) 
            { 
                foreach (var col in columnSet.Columns) 
                {
                    if (col != $"{entityName}id") continue;
                    entity[col] = null;
                }
            }

            return entity;
        }

        public EntityCollection RetrieveMultiple(QueryBase query)
        {
            return new EntityCollection();
        }

        public void Update(Entity entity)
        {
            return;
        }
    }
}
