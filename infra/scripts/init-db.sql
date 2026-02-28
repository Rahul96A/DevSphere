-- Create databases for each service
CREATE DATABASE devsphere_auth;
CREATE DATABASE devsphere_workspace;
CREATE DATABASE devsphere_ai;
CREATE DATABASE devsphere_billing;

-- Enable pgvector extension on AI database
\c devsphere_ai;
CREATE EXTENSION IF NOT EXISTS vector;

-- Enable uuid-ossp on all databases
\c devsphere_auth;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

\c devsphere_workspace;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

\c devsphere_ai;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

\c devsphere_billing;
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
