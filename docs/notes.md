# Create Blob storage resources with the .NET client library

## Step 1: Create the resource group

```sh
$ az group create --location eastus2 --name myResourceGroup
```

## Step 2: Create variables
```sh
resourceGroup=myResourceGroup
location=eastus
accountName=storageacct$RANDOM
```

## Step 3: Create storage account

```sh
az storage account create --name $accountName \
    --resource-group $resourceGroup \
    --location $location \
    --sku Standard_LRS 

$ echo $accountName
```

## Step 4: Create user primary variable to assign a role

```sh
userPrincipal=$(az rest --method GET --url https://graph.microsoft.com/v1.0/me \
    --headers 'Content-Type=application/json' \
    --query userPrincipalName --output tsv)
```

## Step 5: Create resourceID variable

```sh
resourceID=$(az storage account show --name $accountName \
    --resource-group $resourceGroup \
    --query id --output tsv)
```

## Step 6: Assign role 

```sh
$ az role assignment create --assignee $userPrincipal \
    --role "Storage Blob Data Owner" \
    --scope $resourceID
```