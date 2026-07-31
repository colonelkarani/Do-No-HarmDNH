import sys
import subprocess
from datetime import datetime

def run_git_command(command):
    """Executes a git command and handles errors."""
    try:
        result = subprocess.run(command, check=True, text=True, capture_output=True)
        if result.stdout:
            print(result.stdout.strip())
    except subprocess.CalledProcessError as e:
        print(f"Error executing {' '.join(command)}:\n{e.stderr.strip()}")
        return False
    return True

def auto_commit():
    # 1. Check for command-line arguments to build the commit message
    if len(sys.argv) > 1:
        # Joins all arguments passed after the filename into a single string
        commit_message = " ".join(sys.argv[1:])
    else:
        # Fallback to timestamp if no argument is given
        current_time = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        commit_message = f"Auto-commit: {current_time}"

    # 2. Stage all changes
    print("Staging changes...")
    if not run_git_command(["git", "add", "."]):
        return

    # 3. Commit changes
    print(f"Committing with message: '{commit_message}'...")
    if not run_git_command(["git", "commit", "-m", commit_message]):
        return

    # 4. Push to remote
    print("Pushing to remote repository...")
    run_git_command(["git", "push", "origin", "main"])

if __name__ == "__main__":
    auto_commit()

