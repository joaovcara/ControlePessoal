CREATE TABLE passwordresettokens (
    token       VARCHAR(255) PRIMARY KEY,
    email       VARCHAR(255),
    expiration  TIMESTAMP
);
