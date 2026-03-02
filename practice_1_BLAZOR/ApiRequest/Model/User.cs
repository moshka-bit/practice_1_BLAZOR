namespace practice_1_BLAZOR.ApiRequest.Model;

// all data
public class UserDataShort
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string Description {get; set;}
    public string Password { get; set; }
    public int RoleId { get; set; }
}

// getAllUsers
public class UserData
{
    public UserDataContainer data { get; set; }
    public bool status { get; set; }
}
public class UserDataContainer
{
    public List<UserDataShort> users { get; set; }
}

// Registration
public class ReqDataUser
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Description {get; set;}
    public string Password { get; set; }
}

public class UserAddData
{
    public bool status { get; set; }
}

// Authorization
public class AuthorizationUser
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class AuthorizationUserData
{
    public UserDataShort user { get; set; }
    public bool status { get; set; } 
}

// Editing
public class PutUser
{
    public string Email { get; set; }
    
    public string Name { get; set; }
    
    public string Description {get; set;}
    
    public string Password { get; set; }
}

public class PutUserData
{
    public bool status { get; set; }
}

// Deleting
public class DeleteUserData
{
    public bool status { get; set; }
}

// Add new user by Admin
public class NewUserWithRole
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Password { get; set; }
    public int RoleId { get; set; }
}

public class NewUserWithRoleData
{
    public bool status { get; set; }
}