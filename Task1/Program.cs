


        PostRepository postRepository = new PostRepository();
        postRepository.CreatePost("Первый пост", "Описание первого поста", 1);
        postRepository.CreatePost("Второй пост", "Описание второго поста", 2);
        postRepository.CreatePost("Третий пост", "Описание третьего поста", 1);

        Console.WriteLine("=== Все посты ===");
        postRepository.GetPosts();

        Console.WriteLine("\n=== Поиск поста по имени ===");
        var foundByName = postRepository
            .GetType()
            .GetMethod("GetPostByName")
            ?.Invoke(postRepository, new object[] { "Второй пост" });
        Console.WriteLine(foundByName ?? "Не найден");

        Console.WriteLine("\n=== Удаляем пост с индексом 0 ===");
        postRepository.DeletePost(0);
        postRepository.GetPosts();

        Console.WriteLine("\nНажмите Enter для выхода...");
        Console.ReadLine();
    
