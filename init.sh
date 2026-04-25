#!/bin/bash
set -e

if [ -z "$1" ]; then
    echo "Usage: ./init.sh <ProjectName>"
    echo "Example: ./init.sh BugetDeBuzunar"
    exit 1
fi

PROJECT_NAME="$1"
LOWER_NAME=$(echo "$1" | tr '[:upper:]' '[:lower:]')

echo "🚀 Initializing project: $PROJECT_NAME"

# Find-replace in all text files
find . -type f \( -name "*.cs" -o -name "*.csproj" -o -name "*.sln" -o -name "*.json" \
    -o -name "*.md" -o -name "*.razor" -o -name "*.xaml" -o -name "*.props" -o -name "*.ts" \
    -o -name "*.toml" \) \
    -not -path "./.git/*" \
    -exec sed -i "s/AppName/$PROJECT_NAME/g" {} +

# Lowercase replacements
find . -type f \( -name "*.json" -o -name "*.toml" \) \
    -not -path "./.git/*" \
    -exec sed -i "s/appname/$LOWER_NAME/g" {} +

# Rename directories (deepest first)
find . -depth -type d -name "*AppName*" -not -path "./.git/*" | while read dir; do
    newdir=$(echo "$dir" | sed "s/AppName/$PROJECT_NAME/g")
    mv "$dir" "$newdir"
done

# Rename files
find . -type f -name "*AppName*" -not -path "./.git/*" | while read file; do
    newfile=$(echo "$file" | sed "s/AppName/$PROJECT_NAME/g")
    mv "$file" "$newfile"
done

# Rename .sln
if [ -f "AppName.sln" ]; then
    mv "AppName.sln" "$PROJECT_NAME.sln"
fi

# Init git
git init
git add .
git commit -m "chore: initial project structure from template"

echo ""
echo "✅ Project $PROJECT_NAME created!"
echo ""
echo "Next steps:"
echo "  dotnet restore"
echo "  dotnet test"
echo "  Read docs/CONSTITUTION.md"
