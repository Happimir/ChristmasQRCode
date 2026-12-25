targetScope = 'subscription'

param resourceGroupName string = 'rg-christmas-gift-2026'
param location string = 'eastus2'

resource giftGroup 'Microsoft.Resources/resourceGroups@2025-04-01' = {
  name: resourceGroupName
  location: location
}
