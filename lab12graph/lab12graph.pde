int radius =70;  
float tangentLength = 85;  
PVector[] tangentPoints = new PVector[6];  
PVector[] tangentStarts = new PVector[6];  
PVector[] tangentEnds = new PVector[6];  
PVector[] currentPoints = new PVector[6];  
float[] progresses = new float[6];  
boolean[] tangentsDone = new boolean[6]; 
int numTangents = 0; 

void setup() {
  size(400, 400);
  background(255); 
  translate(width / 2, height / 2);

  stroke(0);
  strokeWeight(2);
  ellipse(0, 0, radius * 2, radius * 2);  

  for (int i = 0; i < 6; i++) {
    float angle = TWO_PI / 6 * i;
    
    tangentPoints[i] = new PVector(radius * cos(angle), radius * sin(angle));
    
    PVector direction = new PVector(-sin(angle), cos(angle));  
    
    if (i == 0) {
      tangentStarts[i] = PVector.add(tangentPoints[i], PVector.mult(direction, -tangentLength / 2));
    } else {
      tangentStarts[i] = tangentEnds[i - 1].copy();
    }

    tangentEnds[i] = PVector.add(tangentPoints[i], PVector.mult(direction, tangentLength / 2));
    
    currentPoints[i] = tangentStarts[i].copy(); 
    progresses[i] = 0;  
    tangentsDone[i] = false;  
  }
}

void draw() {
  translate(width / 2, height / 2);

  stroke(255, 0, 0);  
  strokeWeight(2);

  for (int i = 0; i < numTangents + 1; i++) {
    if (progresses[i] <= 1) {
      currentPoints[i].x = lerp(tangentStarts[i].x, tangentEnds[i].x, progresses[i]);
      currentPoints[i].y = lerp(tangentStarts[i].y, tangentEnds[i].y, progresses[i]);
      
      line(tangentStarts[i].x, tangentStarts[i].y, currentPoints[i].x, currentPoints[i].y);
      
      progresses[i] += 0.02; 
    } else {
      tangentsDone[i] = true;  
    }
  }

  if (tangentsDone[numTangents] && numTangents < 5) {
    numTangents++;  
  }
}
