using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EG.CRM.Base
{
    internal static class PluginExtensions
    {
        /// <summary>
        /// Get the entity from the plugin context input parameters.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityName">Optional target entity name is validated if provided</param>
        /// <returns></returns>
        /// <exception cref="InvalidPluginExecutionException"></exception>
        public static Entity GetEntity(this IPluginExecutionContext context, string entityName = null)
        {
            try
            {
                if (context == null) throw new InvalidPluginExecutionException("The plugin execution context is null.");
                if (!context.InputParameters.ContainsKey("Target")) return null;
                var target = context.InputParameters["Target"];
                if (!(target is Entity)) return null;

                var targetEntity = (Entity)target;

                // check the name of the entity if provided
                if (!string.IsNullOrEmpty(entityName)) 
                {
                    if (targetEntity.LogicalName != entityName) return null;
                }

                return targetEntity;
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }

        public static EntityReference GetEntityReference(this IPluginExecutionContext context, string entityName = null)
        {
            try
            {
                if (context == null) throw new InvalidPluginExecutionException("The plugin execution context is null.");
                if (!context.InputParameters.ContainsKey("Target")) return null;
                var target = context.InputParameters["Target"];
                if (!(target is EntityReference)) return null;

                var targetEntityReference = (EntityReference)target;

                // check the name of the entity if provided
                if (!string.IsNullOrEmpty(entityName))
                {
                    if (targetEntityReference.LogicalName != entityName) return null;
                }

                return targetEntityReference;
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }

        public static string GetPreImageField(this IPluginExecutionContext context, string entityAlias, string fieldName)
        {
            try 
            {
                string returnValue = null;
                var preImageData = context.PreEntityImages.ToList();
                foreach (var kvp in preImageData)
                {
                    // find the entity with the matching alias
                    if (kvp.Key.ToLower() == entityAlias.ToLower())
                    {
                        var entity = kvp.Value;

                        // get the field value
                        if (entity.Attributes.ContainsKey(fieldName))
                        {
                            var fieldValue = entity.Attributes[fieldName];
                            return fieldValue != null ? fieldValue.ToString() : null;
                        }
                        else
                        {
                            throw new InvalidPluginExecutionException($"The field ({fieldName}) provided was not found in the pre-image entity alias ({entityAlias}) data.");
                        }
                    }
                }

                return returnValue;
            } 
            catch (Exception ex) 
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }

        public static string GetPostImageField(this IPluginExecutionContext context, string entityAlias, string fieldName)
        {
            try
            {
                string returnValue = null;
                var postImageData = context.PostEntityImages.ToList();
                foreach (var kvp in postImageData)
                {
                    // find the entity with the matching alias
                    if (kvp.Key.ToLower() == entityAlias.ToLower())
                    {
                        var entity = kvp.Value;

                        // get the field value
                        if (entity.Attributes.ContainsKey(fieldName))
                        {
                            var fieldValue = entity.Attributes[fieldName];
                            return fieldValue != null ? fieldValue.ToString() : null;
                        }
                        else
                        {
                            throw new InvalidPluginExecutionException($"The field ({fieldName}) provided was not found in the post-image entity alias ({entityAlias}) data.");
                        }
                    }
                }

                return returnValue;
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }

        public static T GetField<T>(this Entity entity, string fieldName, T defaultValue)
        {
            try
            {
                if (!entity.Attributes.ContainsKey(fieldName)) throw new InvalidPluginExecutionException($"The field ({fieldName}) provided was not found in the source entity ({entity.LogicalName}) data.");
                if (entity.Attributes[fieldName] != null)
                {
                    return (T)entity.Attributes[fieldName];
                }
                else
                {
                    return defaultValue;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }

        public static void SetField<T>(this Entity entity, string fieldName, T value)
        {
            try 
            {
                if (!entity.Attributes.ContainsKey(fieldName)) throw new InvalidPluginExecutionException($"The field ({fieldName}) provided was not found in the source entity ({entity.LogicalName}) data.");

                entity.Attributes[fieldName] = value;
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
            
        }

        public static List<Entity> FetchData(this IOrganizationService service, FetchExpression fetchQuery)
        {
            try
            {
                return service.RetrieveMultiple(fetchQuery).Entities.ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }

        public static List<Entity> GetData(this IOrganizationService service, QueryExpression queryExpression)
        {
            try
            {
                return service.RetrieveMultiple(queryExpression).Entities.ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException(ex.Message);
            }
        }
    }
}


