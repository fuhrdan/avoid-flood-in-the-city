//*****************************************************************************
//** 1488. Avoid Flood in The City                                  leetcode **
//*****************************************************************************
//** When skies pour twice on lakes once full,                               **
//** A flood will rise unless we're cool.                                    **
//** We track the storms, the days gone by,                                  **
//** And dry the tears before they cry.                                      **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
typedef struct {
    int *parent;
    int n; 
} UnionFind;

static UnionFind* UFCreate(int n) {
    UnionFind* uf = (UnionFind*)malloc(sizeof(UnionFind));
    uf->parent = (int*)malloc(sizeof(int) * (n + 1));
    uf->n = n;
    for (int i = 0; i <= n; ++i) uf->parent[i] = i;
    return uf;
}

static inline int UFFind(UnionFind* uf, int x) {
    if (x > uf->n) return uf->n;
    int *p = uf->parent;
    int root = x;
    while (p[root] != root) root = p[root];
    while (p[x] != root) {
        int nxt = p[x];
        p[x] = root;
        x = nxt;
    }
    return root;
}

static inline void UFUnionNext(UnionFind* uf, int x) {
    int next = x + 1;
    if (next <= uf->n) uf->parent[x] = UFFind(uf, next);
    else uf->parent[x] = uf->n;
}

static inline void UFFree(UnionFind* uf) {
    free(uf->parent);
    free(uf);
}

typedef struct {
    int cap; 
    int mask;
    int size;
    int *keys;
    int *vals;
} FastMap;

static FastMap* fmap_create(int n) {
    int cap = 1;
    int target = (n <= 1) ? 2 : (n * 2);
    while (cap < target) cap <<= 1;
    FastMap* m = (FastMap*)malloc(sizeof(FastMap));
    m->cap = cap;
    m->mask = cap - 1;
    m->size = 0;
    m->keys = (int*)malloc(sizeof(int) * cap);
    m->vals = (int*)malloc(sizeof(int) * cap);
    memset(m->keys, 0, sizeof(int) * cap);
    return m;
}

static inline void fmap_free(FastMap* m) {
    free(m->keys);
    free(m->vals);
    free(m);
}

static inline int fmap_get(FastMap* m, int key) {
    unsigned idx = ((unsigned)key * 2654435761u) & (unsigned)m->mask;
    int *keys = m->keys;
    while (1) {
        int k = keys[idx];
        if (k == 0) return -1; /* empty */
        if (k == key) return m->vals[idx];
        idx = (idx + 1) & m->mask;
    }
}

static inline void fmap_put(FastMap* m, int key, int val) {
    unsigned idx = ((unsigned)key * 2654435761u) & (unsigned)m->mask;
    int *keys = m->keys;
    int *vals = m->vals;
    while (1) {
        int k = keys[idx];
        if (k == 0) {
            keys[idx] = key;
            vals[idx] = val;
            m->size++;
            return;
        }
        if (k == key) {
            vals[idx] = val;
            return;
        }
        idx = (idx + 1) & m->mask;
    }
}

int* avoidFlood(int* rains, int rainsSize, int* returnSize) {
    *returnSize = rainsSize;
    int* ans = (int*)malloc(sizeof(int) * rainsSize);
    for (int i = 0; i < rainsSize; ++i) ans[i] = 1;

    UnionFind* uf = UFCreate(rainsSize);
    FastMap* lastRain = fmap_create(rainsSize);

    for (int i = 0; i < rainsSize; ++i) {
        int lake = rains[i];
        if (lake > 0) {
            ans[i] = -1;
            UFUnionNext(uf, i);

            int prev = fmap_get(lastRain, lake);
            if (prev != -1) {
                int dry = UFFind(uf, prev + 1); 
                if (dry >= i) {
                    free(ans);
                    UFFree(uf);
                    fmap_free(lastRain);
                    *returnSize = 0;
                    return (int*)malloc(0);
                }
                ans[dry] = lake;     
                UFUnionNext(uf, dry);
                fmap_put(lastRain, lake, i);
            } else {
                fmap_put(lastRain, lake, i);
            }
        }
    }

    UFFree(uf);
    fmap_free(lastRain);
    return ans;
}