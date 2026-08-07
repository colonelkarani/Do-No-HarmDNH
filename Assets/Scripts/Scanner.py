import sys
import os
from pathlib import Path

sys.stdout.reconfigure(encoding='utf-8')

def generate_directory_tree(start_dir, max_depth=3):
    """
    Generates a text-based tree structure of a directory.
    Outputs folder and file layouts perfect for sharing with AI.
    """
    start_path = Path(start_dir).resolve()
    print(f"📦 PROJECT ROOT: {start_path.name}/\n" + "─" * 40)
    
    for root, dirs, files in os.walk(start_path):
        # Calculate current depth level relative to the start directory
        relative_path = Path(root).relative_to(start_path)
        depth = len(relative_path.parts)
        
        # Skip deep nested folders to avoid overloading the AI with text
        if depth >= max_depth:
            continue
            
        # Draw directory name
        indent = "   " * depth
        if root != str(start_path):
            print(f"{indent}📁 {Path(root).name}/")
            
        # Draw files inside this directory
        file_indent = "   " * (depth + 1)
        for file in files:
            # Skip hidden configuration files
            if not file.startswith('.'):
                print(f"{file_indent}📄 {file}")

# Change '.' to a specific folder path if you don't want to scan the current directory
target_directory = '../' 
generate_directory_tree(target_directory, max_depth=3)
