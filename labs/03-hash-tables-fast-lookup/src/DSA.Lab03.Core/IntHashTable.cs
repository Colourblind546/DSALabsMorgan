using System;
using System.Collections.Generic;

namespace DSA.Lab03
{
    public sealed class IntHashTable<TValue>
    {
        private readonly List<Entry<TValue>>[] _buckets;
        private int _count;

        public IntHashTable(int bucketCount)
        {
            if (bucketCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bucketCount));
            }

            _buckets = new List<Entry<TValue>>[bucketCount];
            for (int i = 0; i < _buckets.Length; ++i)
            {
                _buckets[i] = new List<Entry<TValue>>();
            }
        }

        public int Count => _count;
        public int BucketCount => _buckets.Length;

        public void Set(int key, TValue value)
        {
            // TODO: search only the correct bucket, replace or append.

            int bucketToCheck = key % BucketCount;

            for (int i = 0; i < _buckets[bucketToCheck].Count; i++)
            {
                if (_buckets[bucketToCheck][i].Key == key)
                {
                    _buckets[bucketToCheck][i] = new Entry<TValue>(key, value);
                    return;
                }
            }
            _buckets[bucketToCheck].Add(new Entry<TValue>(key, value));
            _count++;

            // throw new NotImplementedException();
        }

        public bool TryGetValue(int key, out TValue value)
        {
            // TODO: search only the correct bucket.

            int bucketToCheck = key % BucketCount;

            for (int i = 0; i < _buckets[bucketToCheck].Count; i++) 
            {
                if (_buckets[bucketToCheck][i].Key == key)
                {
                    value = _buckets[bucketToCheck][i].Value;
                    return true;
                }
            }
            value = default!;
            return false;
            // throw new NotImplementedException();
        }

        public bool ContainsKey(int key)
        {
            // TODO: reuse the lookup behavior if useful.

            int bucketToCheck = key % BucketCount;

            foreach (Entry<TValue> entry in _buckets[bucketToCheck])
            {
                if (entry.Key == key)
                {
                    return true;
                }
            }

            return false;
            // throw new NotImplementedException();
        }

        private int GetBucketIndex(int key)
        {
            if (key < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(key), "This learning implementation uses non-negative integer keys.");
            }

            return key % _buckets.Length;
        }
    }
}
