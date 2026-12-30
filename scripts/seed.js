use ("ConcurrentJobQueue");

const collection = db.jobs;

const totalDocuments = 1_000_000;
const batchSize = 10_000;

const pendingPercentage = 80;
const processingPercentage = 20;

const now = new Date();

let documents = [];
let inserted = 0;

for (let i = 0; i < totalDocuments; i++) {
    const isPending = (i % 100) < pendingPercentage;

    documents.push({
        Status: isPending ? 0 : 1,
        WorkerId: isPending ? "" : `worker-${i % 10}`,
        LockId: isPending
            ? ObjectId("000000000000000000000000")
            : ObjectId(),
        LockedAt: isPending
            ? new Date(0)
            : new Date(now.getTime() - Math.random() * 300_000),
        LockExpiresAt: isPending
            ? new Date(0)
            : new Date(now.getTime() + Math.random() * 300_000)
    });

    if (documents.length >= batchSize) {
        db.jobs.insertMany(documents, { ordered: false });

        inserted += documents.length;
        documents = [];

        print(`Inserted: ${inserted}`);
    }
}

if (documents.length > 0) {
    db.jobs.insertMany(documents, { ordered: false });
    inserted += documents.length;
}

print(`Finished! Total inserted: ${inserted}`);

db.jobs.createIndex({ Status: 1, LockExpiresAt: 1 });
