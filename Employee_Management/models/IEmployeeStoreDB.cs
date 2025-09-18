namespace Employee_Management.models;

public interface IEmployeeStoreDB
{
    string EmployeesCollectionName { get; set; }
    string ConnectionString { get; set; }
    string DatabaseName { get; set; }
}


