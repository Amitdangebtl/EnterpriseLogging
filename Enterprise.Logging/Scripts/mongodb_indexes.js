use EnterpriseLogging;

db.ApplicationLogs.createIndex({ timestampUtc: -1 });
db.ApplicationLogs.createIndex({ logLevel: 1 });
db.ApplicationLogs.createIndex({ correlationId: 1 });
db.ApplicationLogs.createIndex({ sourceApplication: 1, sourceModule: 1 });
