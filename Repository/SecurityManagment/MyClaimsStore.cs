using System.Security.Claims;

namespace Repository.SecurityManagment
{
    public class MyClaimsStore
    {
        //ClaimType comparison is case in-sensitive where as ClaimValue comparison is case sensitive.
        //claims are not standalone table in identity systm which mean there is no table called claaims
        //and hold claim details and id, instead cleaim always realte to either a role or a user
        //so there is table called usercleaims which has userid  as fk and claims details and claimId
        //and there is table called roleCleaims which has Roleid  as fk and claims details and claimId

        public static List<Claim> AllClaims = new List<Claim>()
    {
        new Claim("HangfireDashborad Role", "True"),
        new Claim("Delete Role","True"),
        new Claim("Edit Role","True"),
        new Claim("Country","USA"),
    };
    }
}