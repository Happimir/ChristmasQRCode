targetScope = 'resourceGroup'

@description('Globally unique name for the gift game static site.')
param siteName string

@description('Azure region that supports Static Web Apps.')
param location string

resource site 'Microsoft.Web/staticSites@2024-11-01' = {
  name: siteName
  location: location
  sku: {
    name: 'Free'
    tier: 'Free'
  }
  properties: {}
}

output hostname string = site.properties.defaultHostname
