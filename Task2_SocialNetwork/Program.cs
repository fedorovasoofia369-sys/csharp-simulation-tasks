using System;
using System.Collections.Generic;
using System.Linq;

namespace Task2_SocialNetwork
{
    public struct Comment
    {
        public string AuthorNickname;
        public string Text;
        public DateTime CreatedAt;

        public Comment(string authorNickname, string text, DateTime createdAt)
        {
            AuthorNickname = authorNickname;
            Text = text;
            CreatedAt = createdAt;
        }

        public override string ToString() => $"[{CreatedAt:dd.MM.yyyy HH:mm}] {AuthorNickname}: {Text}";
    }

    public class Post
    {
        public DateTime CreatedAt { get; }
        public string Text { get; set; }
        public int Likes { get; private set; }
        public List<Comment> Comments { get; } = new List<Comment>();

        public Post(string text, DateTime createdAt)
        {
            Text = text;
            CreatedAt = createdAt;
            Likes = 0;
        }

        public void AddLike() => Likes++;

        public void AddComment(string authorNickname, string text)
        {
            Comments.Add(new Comment(authorNickname, text, DateTime.Now));
        }

        public void PrintDetails()
        {
            Console.WriteLine($"  Дата: {CreatedAt:dd.MM.yyyy HH:mm} | Лайків: {Likes}");
            Console.WriteLine($"  Текст: {Text}");
            Console.WriteLine($"  Коментарі ({Comments.Count}):");
            if (Comments.Count == 0)
            {
                Console.WriteLine("    (немає коментарів)");
            }
            else
            {
                foreach (var comment in Comments)
                {
                    Console.WriteLine($"    - {comment}");
                }
            }
            Console.WriteLine("  ----------------------------------------");
        }
    }

    public class User
    {
        public string Name { get; }
        public string Email { get; }
        public string Nickname { get; }
        public List<Post> Posts { get; } = new List<Post>();

        public User(string name, string email, string nickname)
        {
            Name = name;
            Email = email;
            Nickname = nickname.StartsWith("@") ? nickname : $"@{nickname}";
        }

        public Post CreatePost(string text, DateTime? createdAt = null)
        {
            var post = new Post(text, createdAt ?? DateTime.Now);
            Posts.Add(post);
            return post;
        }

        public bool DeletePost(int indexFromOne)
        {
            int index = indexFromOne - 1;
            if (index < 0 || index >= Posts.Count)
                return false;

            Posts.RemoveAt(index);
            return true;
        }

        public void ViewLastFivePostsOf(User otherUser)
        {
            Console.WriteLine($"\n{Nickname} переглядає останні пости {otherUser.Nickname} ({otherUser.Name}):");
            var lastPosts = otherUser.Posts
                .TakeLast(5)
                .Reverse()
                .ToList();

            if (lastPosts.Count == 0)
            {
                Console.WriteLine("  У користувача ще немає постів.");
                return;
            }

            for (int i = 0; i < lastPosts.Count; i++)
            {
                Console.WriteLine($"  Пост #{i + 1}:");
                lastPosts[i].PrintDetails();
            }
        }

        public void LikePost(Post post)
        {
            post.AddLike();
            Console.WriteLine($"{Nickname} поставив лайк посту \"{post.Text}\" (тепер лайків: {post.Likes})");
        }

        public void CommentPost(Post post, string commentText)
        {
            post.AddComment(Nickname, commentText);
            Console.WriteLine($"{Nickname} прокоментував пост \"{post.Text}\": \"{commentText}\"");
        }
    }

    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            List<User> users = SeedUsersAndPosts();
            SimulateActivity(users);
        }

        private static List<User> SeedUsersAndPosts()
        {
            var alice = new User("Аліса", "alice@example.com", "@alice_dev");
            var bob = new User("Богдан", "bohdan@example.com", "@bohdan_k");
            var clara = new User("Клара", "clara@example.com", "@clara_art");

            for (int i = 1; i <= 6; i++)
            {
                alice.CreatePost($"Пост №{i} від Аліси про C# та розробку.", DateTime.Now.AddHours(-10 + i));
            }

            bob.CreatePost("Ранкова кава та новий проєкт.", DateTime.Now.AddHours(-4));
            bob.CreatePost("Хто вже дивився нові серіали цього тижня?", DateTime.Now.AddHours(-1));

            clara.CreatePost("Новий ескіз готовий!", DateTime.Now.AddHours(-2));

            return new List<User> { alice, bob, clara };
        }

        private static void SimulateActivity(List<User> users)
        {
            User alice = users[0];
            User bob = users[1];
            User clara = users[2];

            bob.ViewLastFivePostsOf(alice);

            Post bobsLatestPost = bob.Posts.Last();
            clara.LikePost(bobsLatestPost);
            clara.CommentPost(bobsLatestPost, "Порадь щось цікаве на вечір!");

            alice.CreatePost("Щойно написала ще один корисний пост!");
            bool deleted = alice.DeletePost(1);
            Console.WriteLine($"\n{alice.Nickname} видалила свій 1-й пост: {(deleted ? "успішно" : "не вдалося")}");

            bob.ViewLastFivePostsOf(alice);

            Console.WriteLine($"\nОновлений пост {bob.Nickname}:");
            bobsLatestPost.PrintDetails();
        }
    }
}