using System.Text.RegularExpressions;

public static class TechTermNormalizer
{
    private static readonly (string Raw, string Normalized)[] Terms =
    [
        // Languages with symbols
        ("c++", "cplusplus"),
        ("c#", "csharp"),
        ("f#", "fsharp"),
        ("q#", "qsharp"),
        ("objective-c", "objectivec"),
        ("obj-c", "objectivec"),

        // .NET family
        ("asp.net core", "aspnetcore"),
        ("asp.net mvc", "aspnetmvc"),
        ("asp.net", "aspnet"),
        (".net maui", "dotnetmaui"),
        (".net core", "dotnetcore"),
        (".net framework", "dotnetframework"),
        (".net", "dotnet"),

        // Node / JS ecosystem
        ("node.js", "nodejs"),
        ("next.js", "nextjs"),
        ("nuxt.js", "nuxtjs"),
        ("vue.js", "vuejs"),
        ("react.js", "reactjs"),
        ("express.js", "expressjs"),
        ("nest.js", "nestjs"),
        ("three.js", "threejs"),
        ("socket.io", "socketio"),
        ("d3.js", "d3js"),
        ("p5.js", "p5js"),
        ("solid.js", "solidjs"),
        ("alpine.js", "alpinejs"),
        ("fly.io", "flyio"),

        // SQL variants
        ("pl/sql", "plsql"),
        ("t-sql", "tsql"),

        // Python
        ("scikit-learn", "scikitlearn"),
        ("langchain", "langchain"),
        ("llama-index", "llamaindex"),

        // Java
        ("spring boot", "springboot"),
        ("spring mvc", "springmvc"),
        ("jakarta ee", "jakartaee"),
        ("java ee", "javaee"),
        ("j2ee", "javaee"),
        ("graalvm", "graalvm"),

        // .NET frameworks
        ("entity framework core", "efcore"),
        ("entity framework", "entityframework"),
        ("ef core", "efcore"),
        ("razor pages", "razorpages"),

        // CSS / UI
        ("tailwind css", "tailwindcss"),
        ("tailwind", "tailwindcss"),
        ("material ui", "materialui"),
        ("shadcn/ui", "shadcnui"),
        ("chakra ui", "chakraui"),
        ("ant design", "antdesign"),

        // Mobile
        ("react native", "reactnative"),
        ("jetpack compose", "jetpackcompose"),

        // Databases
        ("ms sql server", "mssqlserver"),
        ("sql server", "mssqlserver"),
        ("cosmos db", "cosmosdb"),
        ("azure service bus", "azureservicebus"),
        ("aws lambda", "awslambda"),
        ("aws sqs", "awssqs"),
        ("aws sns", "awssns"),
        ("amazon web services", "aws"),

        // Cloud
        ("azure devops", "azuredevops"),
        ("google cloud platform", "gcp"),
        ("google cloud", "gcp"),
        ("digital ocean", "digitalocean"),
        ("cloudflare workers", "cloudflareworkers"),

        // DevOps
        ("docker compose", "dockercompose"),
        ("argo cd", "argocd"),
        ("flux cd", "fluxcd"),
        ("github actions", "githubactions"),
        ("gitlab ci", "gitlabci"),
        ("circle ci", "circleci"),
        ("new relic", "newrelic"),

        // AI / ML
        ("hugging face", "huggingface"),
        ("stable diffusion", "stablediffusion"),
        ("great expectations", "greatexpectations"),
        ("open ai", "openai"),
        ("gpt-4o", "gpt4o"),
        ("gpt-4", "gpt4"),
        ("gpt-3.5", "gpt35"),

        // Protocols
        ("rest api", "restapi"),
        ("oauth 2", "oauth2"),
        ("oauth2", "oauth2"),
        ("openid connect", "openidconnect"),
        ("json:api", "jsonapi"),
        ("json api", "jsonapi"),
        ("proto buf", "protobuf"),
        ("web socket", "websocket"),

        // IDEs
        ("vs code", "vscode"),
        ("visual studio", "visualstudio"),
        ("android studio", "androidstudio"),
    ];

    // Normalized → Display (canonical pretty name)
    private static readonly Dictionary<string, string> NormalizedToDisplay = new()
    {
        ["cplusplus"] = "C++",
        ["csharp"] = "C#",
        ["fsharp"] = "F#",
        ["qsharp"] = "Q#",
        ["objectivec"] = "Objective-C",
        ["aspnetcore"] = "ASP.NET Core",
        ["aspnetmvc"] = "ASP.NET MVC",
        ["aspnet"] = "ASP.NET",
        ["dotnetmaui"] = ".NET MAUI",
        ["dotnetcore"] = ".NET Core",
        ["dotnetframework"] = ".NET Framework",
        ["dotnet"] = ".NET",
        ["nodejs"] = "Node.js",
        ["nextjs"] = "Next.js",
        ["nuxtjs"] = "Nuxt.js",
        ["vuejs"] = "Vue.js",
        ["reactjs"] = "React.js",
        ["expressjs"] = "Express.js",
        ["nestjs"] = "Nest.js",
        ["threejs"] = "Three.js",
        ["socketio"] = "Socket.IO",
        ["d3js"] = "D3.js",
        ["p5js"] = "p5.js",
        ["solidjs"] = "Solid.js",
        ["alpinejs"] = "Alpine.js",
        ["flyio"] = "Fly.io",
        ["plsql"] = "PL/SQL",
        ["tsql"] = "T-SQL",
        ["rlang"] = "R",
        ["scikitlearn"] = "scikit-learn",
        ["pytorch"] = "PyTorch",
        ["tensorflow"] = "TensorFlow",
        ["keras"] = "Keras",
        ["fastapi"] = "FastAPI",
        ["flask"] = "Flask",
        ["djangorest"] = "Django REST",
        ["django"] = "Django",
        ["langchain"] = "LangChain",
        ["llamaindex"] = "LlamaIndex",
        ["springboot"] = "Spring Boot",
        ["springmvc"] = "Spring MVC",
        ["spring"] = "Spring",
        ["hibernate"] = "Hibernate",
        ["micronaut"] = "Micronaut",
        ["quarkus"] = "Quarkus",
        ["jakartaee"] = "Jakarta EE",
        ["javaee"] = "Java EE",
        ["graalvm"] = "GraalVM",
        ["efcore"] = "EF Core",
        ["entityframework"] = "Entity Framework",
        ["blazor"] = "Blazor",
        ["razorpages"] = "Razor Pages",
        ["signalr"] = "SignalR",
        ["dotnetmaui"] = ".NET MAUI",
        ["reactnative"] = "React Native",
        ["react"] = "React",
        ["angular"] = "Angular",
        ["vue"] = "Vue",
        ["svelte"] = "Svelte",
        ["qwik"] = "Qwik",
        ["astro"] = "Astro",
        ["remix"] = "Remix",
        ["htmx"] = "HTMX",
        ["jquery"] = "jQuery",
        ["tailwindcss"] = "Tailwind CSS",
        ["bootstrap"] = "Bootstrap",
        ["materialui"] = "Material UI",
        ["shadcnui"] = "shadcn/ui",
        ["chakraui"] = "Chakra UI",
        ["antdesign"] = "Ant Design",
        ["flutter"] = "Flutter",
        ["jetpackcompose"] = "Jetpack Compose",
        ["swiftui"] = "SwiftUI",
        ["xamarin"] = "Xamarin",
        ["postgresql"] = "PostgreSQL",
        ["mysql"] = "MySQL",
        ["mariadb"] = "MariaDB",
        ["mssqlserver"] = "SQL Server",
        ["sqlite"] = "SQLite",
        ["cockroachdb"] = "CockroachDB",
        ["mongodb"] = "MongoDB",
        ["dynamodb"] = "DynamoDB",
        ["cosmosdb"] = "CosmosDB",
        ["firestore"] = "Firestore",
        ["cassandra"] = "Cassandra",
        ["scylladb"] = "ScyllaDB",
        ["redis"] = "Redis",
        ["elasticsearch"] = "Elasticsearch",
        ["opensearch"] = "OpenSearch",
        ["meilisearch"] = "Meilisearch",
        ["typesense"] = "Typesense",
        ["neo4j"] = "Neo4j",
        ["influxdb"] = "InfluxDB",
        ["timescaledb"] = "TimescaleDB",
        ["clickhouse"] = "ClickHouse",
        ["duckdb"] = "DuckDB",
        ["snowflake"] = "Snowflake",
        ["bigquery"] = "BigQuery",
        ["redshift"] = "Redshift",
        ["databricks"] = "Databricks",
        ["pinecone"] = "Pinecone",
        ["weaviate"] = "Weaviate",
        ["qdrant"] = "Qdrant",
        ["chromadb"] = "ChromaDB",
        ["milvus"] = "Milvus",
        ["pgvector"] = "pgvector",
        ["aws"] = "AWS",
        ["awslambda"] = "AWS Lambda",
        ["awssqs"] = "AWS SQS",
        ["awssns"] = "AWS SNS",
        ["azure"] = "Azure",
        ["azuredevops"] = "Azure DevOps",
        ["azureservicebus"] = "Azure Service Bus",
        ["gcp"] = "Google Cloud",
        ["digitalocean"] = "DigitalOcean",
        ["cloudflare"] = "Cloudflare",
        ["cloudflareworkers"] = "Cloudflare Workers",
        ["vercel"] = "Vercel",
        ["netlify"] = "Netlify",
        ["heroku"] = "Heroku",
        ["flyio"] = "Fly.io",
        ["supabase"] = "Supabase",
        ["firebase"] = "Firebase",
        ["neondb"] = "Neon",
        ["docker"] = "Docker",
        ["dockercompose"] = "Docker Compose",
        ["kubernetes"] = "Kubernetes",
        ["k3s"] = "k3s",
        ["helm"] = "Helm",
        ["argocd"] = "Argo CD",
        ["fluxcd"] = "Flux CD",
        ["terraform"] = "Terraform",
        ["opentofu"] = "OpenTofu",
        ["pulumi"] = "Pulumi",
        ["ansible"] = "Ansible",
        ["githubactions"] = "GitHub Actions",
        ["gitlabci"] = "GitLab CI",
        ["gitlab"] = "GitLab",
        ["github"] = "GitHub",
        ["jenkins"] = "Jenkins",
        ["circleci"] = "CircleCI",
        ["nginx"] = "NGINX",
        ["traefik"] = "Traefik",
        ["istio"] = "Istio",
        ["prometheus"] = "Prometheus",
        ["grafana"] = "Grafana",
        ["opentelemetry"] = "OpenTelemetry",
        ["datadog"] = "Datadog",
        ["newrelic"] = "New Relic",
        ["sentry"] = "Sentry",
        ["kafka"] = "Apache Kafka",
        ["rabbitmq"] = "RabbitMQ",
        ["nats"] = "NATS",
        ["openai"] = "OpenAI",
        ["chatgpt"] = "ChatGPT",
        ["gpt4o"] = "GPT-4o",
        ["gpt4"] = "GPT-4",
        ["gpt35"] = "GPT-3.5",
        ["claude"] = "Claude",
        ["gemini"] = "Gemini",
        ["llama"] = "LLaMA",
        ["mistral"] = "Mistral",
        ["huggingface"] = "Hugging Face",
        ["ollama"] = "Ollama",
        ["stablediffusion"] = "Stable Diffusion",
        ["copilot"] = "Copilot",
        ["mlflow"] = "MLflow",
        ["airflow"] = "Airflow",
        ["dbt"] = "dbt",
        ["npm"] = "npm",
        ["pnpm"] = "pnpm",
        ["yarn"] = "Yarn",
        ["bun"] = "Bun",
        ["deno"] = "Deno",
        ["nuget"] = "NuGet",
        ["cargo"] = "Cargo",
        ["gradle"] = "Gradle",
        ["maven"] = "Maven",
        ["vscode"] = "VS Code",
        ["visualstudio"] = "Visual Studio",
        ["jetbrains"] = "JetBrains",
        ["intellij"] = "IntelliJ",
        ["rider"] = "Rider",
        ["webstorm"] = "WebStorm",
        ["pycharm"] = "PyCharm",
        ["neovim"] = "Neovim",
        ["xcode"] = "Xcode",
        ["androidstudio"] = "Android Studio",
        ["graphql"] = "GraphQL",
        ["restapi"] = "REST API",
        ["grpc"] = "gRPC",
        ["websocket"] = "WebSocket",
        ["oauth2"] = "OAuth 2.0",
        ["oauth"] = "OAuth",
        ["openidconnect"] = "OpenID Connect",
        ["jwt"] = "JWT",
        ["jsonapi"] = "JSON:API",
        ["protobuf"] = "Protocol Buffers",
        ["openapi"] = "OpenAPI",
        ["swagger"] = "Swagger",
        ["webassembly"] = "WebAssembly",
    };

    private static readonly (string Raw, string Normalized)[] SortedTerms =
        Terms.OrderByDescending(t => t.Raw.Length).ToArray();

    /// <summary>Normalize a raw tech string for FTS indexing or querying.</summary>
    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        var result = input.ToLowerInvariant();

        foreach (var (raw, normalized) in SortedTerms)
            result = result.Replace(raw, normalized, StringComparison.Ordinal);

        return result;
    }

    /// <summary>Convert a normalized token back to its canonical display name.</summary>
    public static string Denormalize(string normalizedToken)
    {
        return NormalizedToDisplay.TryGetValue(normalizedToken.ToLowerInvariant(), out var display)
            ? display
            : normalizedToken; // fall back to the token itself
    }

    /// <summary>Denormalize all tokens in a space-separated normalized string.</summary>
    public static string DenormalizeAll(string normalizedText)
    {
        if (string.IsNullOrWhiteSpace(normalizedText))
            return normalizedText;

        var tokens = normalizedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(" ", tokens.Select(Denormalize));
    }

    /// <summary>Normalize input and produce a safe tsquery string for PostgreSQL FTS.</summary>
    public static string ToTsQueryString(string input)
    {
        var normalized = Normalize(input);
        normalized = Regex.Replace(normalized, @"[^\w\s]", " ");
        var tokens = normalized
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct();
        return string.Join(" & ", tokens);
    }

    /// <summary>Try get the display name for a normalized token.</summary>
    public static bool TryDenormalize(string normalizedToken, out string display)
        => NormalizedToDisplay.TryGetValue(normalizedToken.ToLowerInvariant(), out display!);
}