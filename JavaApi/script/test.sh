#!/bin/bash

API_URL="http://localhost:8080/purchase/event_entry/event_info/ajax/ref_select_load"

REQUEST_BODY='{
  "kindRef": 1
}'

echo "======================================"
echo " Contact Selection API Test"
echo "======================================"

echo ""
echo "Request URL:"
echo "$API_URL"

echo ""
echo "Request Body:"
echo "$REQUEST_BODY"

echo ""
echo "Sending request..."
echo ""

RESPONSE=$(curl -s -X POST "$API_URL" \
  -H "Content-Type: application/json" \
  -d "$REQUEST_BODY")

echo "======================================"
echo "Response:"
echo "======================================"

echo "$RESPONSE"

echo ""
echo "======================================"
echo "Test finished"
echo "======================================"