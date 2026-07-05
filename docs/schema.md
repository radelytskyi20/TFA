# Database Schema

```mermaid
erDiagram
    User {
        uuid UserId PK
        varchar(20) Login
    }

    Forum {
        uuid ForumId PK
        text Title
    }

    Topic {
        uuid TopicId PK
        text Title
        timestamptz CreatedAt
        timestamptz UpdatedAt
        uuid UserId FK
        uuid ForumId FK
    }

    Comment {
        uuid CommentId PK
        text Text
        timestamptz CreatedAt
        timestamptz UpdatedAt
        uuid UserId FK
        uuid TopicId FK
    }

    User ||--o{ Topic : "authors"
    User ||--o{ Comment : "authors"
    Forum ||--o{ Topic : "contains"
    Topic ||--o{ Comment : "contains"
```
