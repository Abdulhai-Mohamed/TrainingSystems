using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Entities.Models
{
    [Owned]
    public class RefreshToken
    {
        [JsonIgnore]
        [Key]
        public int Id { get; set; }

        // although that ef create the FK automatically in the db table we will create it manually because we need to use in the code
        [ForeignKey("ApplicationUserId")]
        public string ApplicationUserId { get; set; }

        public string Token { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ExpiresOn { get; set; }
        public DateTime? RevokedOn { get; set; }
        public bool IsActive => RevokedOn == null && !IsExpired;
        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;
        public bool IsRevoked => RevokedOn != null;
    }
}

//Here's a comprehensive explanation of Owned Entity Types in EF Core:

//Key Concepts:

//Owned Entity Types: These are entities that can only exist within the context of another entity, called the "owner." They cannot be independently queried or tracked.
//Owner Entity: The entity that "owns" the owned entity type. It's responsible for the lifecycle of its owned entities.
//Dependent Relationship: The relationship between an owned entity and its owner is a dependent relationship, meaning the owned entity cannot exist without the owner.
//Benefits of Using Owned Entities:

//Simplified Modeling: Model complex relationships more naturally, avoiding explicit foreign key properties and navigation properties.
//Improved Performance: Can reduce database calls and simplify queries, as owned entities are often loaded eagerly with their owners.
//Encapsulation: Enforce data integrity by keeping related data together within the owner entity.
//Clearer Code: Represent domain concepts more accurately, leading to more readable and maintainable code.
//Configuration in EF Core:

//Fluent API:
//Use OwnsOne or OwnsMany methods on the owner entity's configuration:
//C#
//modelBuilder.Entity<Blog>().OwnsOne(b => b.Details);
//modelBuilder.Entity<Order>().OwnsMany(o => o.OrderItems);
//Use code with caution. Learn more
//Data Annotations:
//Apply the[Owned] attribute to the owned entity class:
//C#
//[Owned]
//public class BlogDetails
//{
//    // ...
//}
//Use code with caution. Learn more
//Mapping to Database:

//Owned entities are typically mapped to the same table as their owner entity.
//Their columns are included in the owner's table, often with a prefix or suffix to distinguish them.
//No separate table is created for the owned entity type >>Except if the owner has property of list of theis owened entity  like we do in refresh tokens
//Common Use Cases:

//Address Entities: Model different address types (billing, shipping, etc.) as owned entities within a customer or order entity.
//Document Details: Store additional metadata or content related to a document as owned entities within the document entity.
//Historical Data: Capture historical snapshots of entity states as owned entities, maintaining a clear audit trail.
//Nested Aggregations: Represent complex object hierarchies with owned entities, reflecting domain relationships more accurately.
//Additional Considerations:

//Owned entities can have their own owned entities (nested owned types).
//Owned entities can reference regular entities, but only as dependent relationships.
//Owned entities cannot have explicit keys or indices.
//Owned entities cannot be used with many-to-many relationships.

//Noteeeeeeeeeeeeeeeeeeeeee
//AI said that owned entitty suposed to no be has seprate table but this happen if the owner has list of owned entity
//also note that when we cerate instaace of the owned entity we didnot specifiy to it and id of the owner because it basically not has property of the id of the owner
//it will yeas has column of the id of the owner later in the db which this column created by the ef core
//but in code when we create the insttance we not specifiy the owner id
//sou you may be ask how the ef will know which owner id this owned instance will addd to?
//simply rember that the owner has collection of the owned
//so after create the owned instace we add it to the collection of the owner like this
//ApplicationUser.RefreshTokens.Add(refreshToken);
//and this appleied for owned entits or regular entity when one class(owner or regular) has collection of another entity(owned or regular)