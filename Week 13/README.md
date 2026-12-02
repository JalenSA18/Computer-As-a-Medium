# Week 13
# Computer As a Medium
### Jalen Asomani made Task 1:
### Stop enemies from spawning when you enter something.
### OnTriggerEnter2D(Collider2D other)...
### isSpwaning = false...

### Brody Hemingway made Task 2:
### Remember the health pack you created? Make your health pack spawn randomly in the game!
### Question: A Prefab Asset cannot directly reference a GameObject or Component in the Scene through the Inspector. What should we do? We didn't mention this in the lecture, but it's pretty normal in this situation...
### We can use GameObject.FindGameObjectWithTag() in the Start() function to find the GameObject in the Scene, and then use GetComponent<>() to get the Component we need.
### For example:
### void Start()
### {
###     playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
### }
### This allows the prefab instance to find the Player and access its PlayerHealth script at runtime, as long as the Player already exists in the Scene and has the correct Tag and Component.

### Brody Hemingway made Task 3: 
### Make at least 3 NPCs, all of them should have dialogue appear when you get close to them (OnTriggerEnter2D(Collider2D other))
### The dialogues should be different!

### Video Playthrough of All Three Tasks: 
https://www.youtube.com/watch?v=Z0O2VLIGmTg