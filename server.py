from foundry_local_sdk import Configuration, FoundryLocalManager
 
 
def main():
    # Initialize the Foundry Local SDK
    config = Configuration(app_name="foundry_local_samples")
    FoundryLocalManager.initialize(config)
    manager = FoundryLocalManager.instance
 
    # Download and register all execution providers.
    current_ep = ""
    def ep_progress(ep_name: str, percent: float):
        nonlocal current_ep
        if ep_name != current_ep:
            if current_ep:
                print()
            current_ep = ep_name
        print(f"\r  {ep_name:<30}  {percent:5.1f}%", end="", flush=True)
 
    manager.download_and_register_eps(progress_callback=ep_progress)
    if current_ep:
        print()
 
    # Select and load a model from the catalog
    model = manager.catalog.get_model("qwen2.5-0.5b")
    model.download(
        lambda progress: print(
            f"\rDownloading model: {progress:.2f}%",
            end="",
            flush=True,
        )
    )
    print()
    model.load()
    print("Model loaded and ready.")
 
    # Start the local web service and print the endpoint
    manager.start_web_service()
    print(f"Using endpoint: {manager.urls[0]}")
 
    # Get a chat client
    client = model.get_chat_client()
 
    # Conversational loop
    messages = []
    print("Chat started. Type 'exit' or 'quit' to end.\n")
 
    while True:
        try:
            user_input = input("You: ")
        except (EOFError, KeyboardInterrupt):
            print()
            break
 
        if user_input.strip().lower() in ("exit", "quit"):
            break
 
        messages.append({"role": "user", "content": user_input})
 
        # Stream the response token by token
        print("Assistant: ", end="", flush=True)
        assistant_response = ""
        for chunk in client.complete_streaming_chat(messages):
            if chunk.choices:
                content = chunk.choices[0].delta.content
                if content:
                    assistant_response += content
                    print(content, end="", flush=True)
        print()
 
        messages.append({"role": "assistant", "content": assistant_response})
 
    # Clean up
    model.unload()
    print("Model unloaded.")
 
 
if __name__ == "__main__":
    main()
 