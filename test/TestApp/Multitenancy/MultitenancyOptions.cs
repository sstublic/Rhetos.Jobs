using Rhetos;
using System;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;

namespace TestApp.Multitenancy
{
    [Options("TestApp:Multitenancy")]
    [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Instantiated by the Rhetos configuration binder, see GetOptions<MultitenancyOptions>() in MultiTenantAutofacModule.")]
    internal sealed class MultitenancyOptions
    {
        public bool Enabled { get; set; }

        /// <summary>
        /// Connection string for the central database that contains the table with a list of all tenants and their databases.
        /// </summary>
        public string TenantsConnectionString { get; set; }

        public void ValidateTenantsConnectionString()
        {
            string optionsPath = $"{OptionsAttribute.GetConfigurationPath<MultitenancyOptions>()}:{nameof(TenantsConnectionString)}";
            if (string.IsNullOrEmpty(TenantsConnectionString))
                throw new ArgumentException($"The central tenants database connection string is not configured. ('{optionsPath}')");

            try
            {
                // System.Data.SqlClient is used intentionally, to validate the connection string with the same
                // client library that Rhetos.MsSqlEf6 (EF6) uses at runtime for the tenant databases.
#pragma warning disable CS0618 // 'SqlConnection' is obsolete: 'Use the Microsoft.Data.SqlClient package instead.'
                using var connection = new SqlConnection(TenantsConnectionString);
#pragma warning restore CS0618
                connection.Open();
            }
            catch (Exception e)
            {
                throw new ArgumentException($"Invalid connection string for app initialization. Review the configuration option '{optionsPath}'.", e);
            }
        }
    }
}
