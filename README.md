## 🏗 Decisions

*Strategic choices made to satisfy business requirements while ensuring system stability.*

* **Downloader Instance Management:** The downloader is designed to run as a single, separate background instance. Since the synchronization logic does not require horizontal scaling, a single instance prevents race conditions and redundant API calls. In real application it would be separate instance

* **Throttled Parallelism:** To prevent socket exhaustion and respect Hacker News API rate limits, the system limits (throttles) the number of concurrent threads used to download story details.
    
* **API Validation:** Added validation for the `TopN` parameter. For demonstration purposes, this is capped at a maximum value of **20** to ensure predictable performance.

---

## 💡 Future improvements

* **Decoupled Cache Refresh:** A dedicated background worker can be implemented to update the internal cache used by the API. This ensures that the Presentation layer remains highly responsive by serving pre-fetched data.

* **Resiliency:** **Retry logic** should be added to all outgoing HTTP calls to handle transient network errors gracefully.

*The baseline context in which this solution operates.*

* **Full Dataset Caching:** Given that the "Best Stories" endpoint returns a limited and manageable number of items, we assume it is optimal to cache the entire dataset in memory for nearly instantaneous API responses.

* **Comment Persistence:** While currently unused by the UI (following the **YAGNI** principle), business requirements might change. I have stored them in a simplified manner, assuming that any advanced nested-comment logic belongs in a future iteration.
    

---

## 🛠 Simplifications

*Trade-offs made for the purpose of the technical task or to avoid over-engineering.*

* **Collection Optimization:** For the synchronization of stories (Add/Update/Delete logic), we used standard collection iterations. While `Dictionary` lookups would offer $O(1)$ performance, for a small dataset of ~200 items, the current implementation is efficient enough; anything more would be over-engineering.
* **Conditional Updates:** The sync logic currently performs a full update of the entity properties. In a production environment with higher throughput, we would implement "Dirty Checking" to only update modified columns.
* **Test Coverage:** Formal unit and integration tests were excluded from this submission as the business logic is currently minimal. However, the solution follows a **Testable by Design** approach using interfaces and Dependency Injection, making it ready for future test implementation.