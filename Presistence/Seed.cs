using Domain;
using Microsoft.AspNetCore.Identity;
using Presistence;

namespace Persistence
{
    public class Seed
    {
        public static async Task SeedData(DataContext context,
            UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any() && !context.Activities.Any())
            {
                var bob = new AppUser
                {
                    DisplayName = "Bob",
                    UserName = "bob",
                    Email = "bob@test.com",
                    Photos = [
                        new Photo() {
                            IsMain = true,
                            CreatedAt = DateTime.UtcNow,
                            Id = "rhfv8dph3pplrfoe74xa",
                            Url = "https://res.cloudinary.com/dzlpql6fe/image/upload/v1771603191/rhfv8dph3pplrfoe74xa.png"
                        },
                        new Photo() {
                            IsMain = false,
                            CreatedAt = DateTime.UtcNow,
                            Id = "bmxjbqv92owallpcym27",
                            Url = "https://res.cloudinary.com/dzlpql6fe/image/upload/v1771602432/bmxjbqv92owallpcym27.png"
                        }
                    ]
                };

                var jane = new AppUser
                {
                    DisplayName = "Jane",
                    UserName = "jane",
                    Email = "jane@test.com",
                    Photos = [
                        new Photo() {
                            IsMain = true,
                            CreatedAt = DateTime.UtcNow,
                            Id = "gsci9ziphmcm85vdghgd",
                            Url = "https://res.cloudinary.com/dzlpql6fe/image/upload/v1771603387/gsci9ziphmcm85vdghgd.png"
                        }
                    ]
                };

                var tom = new AppUser
                {
                    DisplayName = "Tom",
                    UserName = "tom",
                    Email = "tom@test.com",
                    Photos = [
                        new Photo() {
                            IsMain = true,
                            CreatedAt = DateTime.UtcNow,
                            Id = "nxzqbtnj7d63rh6kgtmm",
                            Url = "https://res.cloudinary.com/dzlpql6fe/image/upload/v1771603324/nxzqbtnj7d63rh6kgtmm.png"
                        },
                        new Photo() {
                            IsMain = false,
                            CreatedAt = DateTime.UtcNow,
                            Id = "voirh57eond0evswh1xm",
                            Url = "https://res.cloudinary.com/dzlpql6fe/image/upload/v1771603293/voirh57eond0evswh1xm.png"
                        }
                    ]
                };

                await userManager.CreateAsync(bob, "Pa$$w0rd");
                await userManager.CreateAsync(tom, "Pa$$w0rd");
                await userManager.CreateAsync(jane, "Pa$$w0rd");

                bob.Followings = [
                  new() {
                    ObserverId = bob.Id,
                    TargetId = tom.Id
                  },
                  new() {
                    ObserverId = bob.Id,
                    TargetId = jane.Id
                  }
                ];

                tom.Followings = [
                  new() {
                    ObserverId = tom.Id,
                    TargetId = jane.Id
                  }
                ];

                var activities = new List<Activity>
                {
                    new Activity
                    {
                        Title = "Past Activity 1",
                        Date = DateTime.UtcNow.AddMonths(-2),
                        Description = "Activity 2 months ago",
                        Category = "drinks",
                        City = "London",
                        Venue = "Pub",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = bob,
                                IsHost = true
                            }
                        }
                    },
                    new Activity
                    {
                        Title = "Past Activity 2",
                        Date = DateTime.UtcNow.AddMonths(-1),
                        Description = "Activity 1 month ago",
                        Category = "culture",
                        City = "Paris",
                        Venue = "The Louvre",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = bob,
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 1",
                        Date = DateTime.UtcNow.AddMonths(1),
                        Description = "Activity 1 month in future",
                        Category = "music",
                        City = "London",
                        Venue = "Wembly Stadium",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = jane,
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 2",
                        Date = DateTime.UtcNow.AddMonths(2),
                        Description = "Activity 2 months in future",
                        Category = "food",
                        City = "London",
                        Venue = "Jamies Italian",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = bob,
                                IsHost = true
                            },
                            new ActivityAttendee
                            {
                                AppUser = jane,
                                IsHost = false
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 3",
                        Date = DateTime.UtcNow.AddMonths(3),
                        Description = "Activity 3 months in future",
                        Category = "drinks",
                        City = "London",
                        Venue = "Pub",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = true                            
                            },
                            new ActivityAttendee
                            {
                                AppUser = bob,
                                IsHost = false                            
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 4",
                        Date = DateTime.UtcNow.AddMonths(4),
                        Description = "Activity 4 months in future",
                        Category = "culture",
                        City = "London",
                        Venue = "British Museum",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = true                            
                            }
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 5",
                        Date = DateTime.UtcNow.AddMonths(5),
                        Description = "Activity 5 months in future",
                        Category = "drinks",
                        City = "London",
                        Venue = "Punch and Judy",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = bob,
                                IsHost = true                            
                            },
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = false                            
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 6",
                        Date = DateTime.UtcNow.AddMonths(6),
                        Description = "Activity 6 months in future",
                        Category = "music",
                        City = "London",
                        Venue = "O2 Arena",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = jane,
                                IsHost = true                            
                            },
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = false                            
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 7",
                        Date = DateTime.UtcNow.AddMonths(7),
                        Description = "Activity 7 months in future",
                        Category = "travel",
                        City = "Berlin",
                        Venue = "All",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = bob,
                                IsHost = true                            
                            },
                            new ActivityAttendee
                            {
                                AppUser = jane,
                                IsHost = false                            
                            },
                        }
                    },
                    new Activity
                    {
                        Title = "Future Activity 8",
                        Date = DateTime.UtcNow.AddMonths(8),
                        Description = "Activity 8 months in future",
                        Category = "drinks",
                        City = "London",
                        Venue = "Pub",
                        Attendees = new List<ActivityAttendee>
                        {
                            new ActivityAttendee
                            {
                                AppUser = jane,
                                IsHost = true                            
                            },
                            new ActivityAttendee
                            {
                                AppUser = tom,
                                IsHost = false                            
                            },
                        }
                    }
                };

                await context.Activities.AddRangeAsync(activities);
                await context.SaveChangesAsync();
            }
        }
    }
}
