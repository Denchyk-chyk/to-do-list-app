namespace WebApp.Infrastructure;

/// <summary>
/// Static helper for centralized management of application URLs and action names.
/// </summary>
public static class ControllersNavigator
{
    /// <summary>
    /// Contains common action names used across multiple controllers.
    /// </summary>
    public static class CommonActions
    {
        /// <summary>The name of the action to list all items.</summary>
        public const string AllAction = "All";
        /// <summary>The name of the action to add a new item.</summary>
        public const string AddAction = "Add";
        /// <summary>The name of the action to edit an existing item.</summary>
        public const string EditAction = "Edit";
        /// <summary>The name of the action to delete an item.</summary>
        public const string DeleteAction = "Delete";
        /// <summary>The name of the action to remove an item.</summary>
        public const string RemoveAction = "Remove";
        /// <summary>The name of the action to create a new record.</summary>
        public const string CreateAction = "Create";
    }

    /// <summary>
    /// Navigation constants for To-do List management.
    /// </summary>
    public static class TodoLists
    {
        /// <summary>The name of the controller for to-do lists.</summary>
        public const string Controller = "Lists";
    }

    /// <summary>
    /// Navigation constants for Authentication and Authorization.
    /// </summary>
    public static class Auth
    {
        /// <summary>The name of the authentication controller.</summary>
        public const string Controller = "Auth";
        /// <summary>The name of the login action.</summary>
        public const string LoginAction = "Login";
        /// <summary>The name of the logout action.</summary>
        public const string LogoutAction = "Logout";
        /// <summary>The name of the registration action.</summary>
        public const string RegisterAction = "Register";
    }

    /// <summary>
    /// Navigation constants for Task management.
    /// </summary>
    public static class TodoTasks
    {
        /// <summary>The name of the tasks controller.</summary>
        public const string Controller = "Tasks";
        /// <summary>The name of the action to start a task.</summary>
        public const string StartAction = "Start";
        /// <summary>The name of the action to finish a task.</summary>
        public const string FinishAction = "Finish";
        /// <summary>The name of the action to search for tasks.</summary>
        public const string SearchAction = "Search";
        /// <summary>The name of the action to view task details.</summary>
        public const string DetailsAction = "Details";
        /// <summary>The name of the action to reassign a task.</summary>
        public const string ReassignAction = "Reassign";
        /// <summary>The name of the action to view assigned tasks.</summary>
        public const string AssignedAction = "Assigned";
    }

    /// <summary>
    /// Navigation constants for Tag management.
    /// </summary>
    public static class Tags
    {
        /// <summary>The name of the tags controller.</summary>
        public const string Controller = "Tags";
    }
}
