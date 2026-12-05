
import os

import httpx
from dotenv import load_dotenv

load_dotenv()

BASE_URL = os.getenv(
    "COMMERCE_API_BASE_URL",
    "https://localhost:7151"
)

VERIFY_SSL = (
    os.getenv("COMMERCE_API_VERIFY_SSL", "true").lower() == "true"
)


class CommerceApiClient:

    async def search_products(
        self,
        search: str,
        page: int = 1,
        page_size: int = 10
    ):
        async with httpx.AsyncClient(
            base_url=BASE_URL,
            verify=VERIFY_SSL,
            timeout=15.0
        ) as client:

            response = await client.get(
                "/api/products",
                params={
                    "search": search,
                    "page": page,
                    "pageSize": page_size
                }
            )

            response.raise_for_status()
            return response.json()

    async def get_product_inventory(self, product_id: int):
        async with httpx.AsyncClient(
            base_url=BASE_URL,
            verify=VERIFY_SSL,
            timeout=15.0
        ) as client:

            response = await client.get(
                f"/api/inventory/{product_id}"
            )

            if response.status_code == 404:
                return None

            response.raise_for_status()
            return response.json()

    async def execute_analytics_query(self, sql: str):
        async with httpx.AsyncClient(
            base_url=BASE_URL,
            verify=VERIFY_SSL,
            timeout=20.0
        ) as client:

            response = await client.post(
                "/api/analytics/query",
                json={"sql": sql}
            )
  
            response.raise_for_status()
            return response.json()
commerce_api_client = CommerceApiClient()
